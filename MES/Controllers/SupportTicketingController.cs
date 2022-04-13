using Helpers;
using MES.Domain.Models;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Application.Web.Extensions;
using MES.Mvc.Helpers;
using MES.Domain.Base.Interfaces;
using MES.Application.Interfaces.SupportTicketing;
using MES.Application.ViewModels.SupportTicketing;
using MES.Application.Interfaces.System;
using MES.Application.Library.PresentationNotifier;
using MES.Application.Library.StaticContents;
using MES.Application.Interfaces;
using X.PagedList;
using MES.Application.ViewModels.System;

namespace MES.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class SupportTicketingController : BaseController
    {
        private readonly IWebHostEnvironment _environment;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISystemSubModuleService _systemSubModuleService;
        private readonly ISystemFunctionService _systemFunctionService;
        private readonly ISupportTicketingTypeService _supportTicketingTypeService;
        private readonly ISupportTicketingRoomService _supportTicketingRoomService;
        private readonly ISupportTicketingMessageService _supportTicketingMessageService;
        private readonly ISupportTicketingSupporterService _supportTicketingSupporterService;
        private readonly ISupportTicketingSupporterAccessService _supportTicketingSupporterAccessService;
        private readonly IAdvancedSearchService _advancedSearch;

        public SupportTicketingController(IWebHostEnvironment environment, GenerateViewNotification notification, UserManager<ApplicationUser> userManager, IStringLocalizer<MessageResource> localizer, ISupportTicketingTypeService supportTicketingTypeService, ISupportTicketingRoomService supportTicketingRoomService, ISupportTicketingMessageService supportTicketingMessageService, ISupportTicketingSupporterService supportTicketingSupporterService, ISupportTicketingSupporterAccessService supportTicketingSupporterAccessService, IUnitOfWork unitOfWork, ISystemSubModuleService systemSubModuleService, ISystemFunctionService systemFunctionService, IAdvancedSearchService advancedSearch)
        {
            _environment = environment;
            _notification = notification;
            _userManager = userManager;
            _localizer = localizer;
            _supportTicketingTypeService = supportTicketingTypeService;
            _supportTicketingRoomService = supportTicketingRoomService;
            _supportTicketingMessageService = supportTicketingMessageService;
            _supportTicketingSupporterService = supportTicketingSupporterService;
            _supportTicketingSupporterAccessService = supportTicketingSupporterAccessService;
            _unitOfWork = unitOfWork;
            _systemSubModuleService = systemSubModuleService;
            _systemFunctionService = systemFunctionService;
            _advancedSearch = advancedSearch;
        }

        #region Management (For Supporter)
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "User Ticket List")]
        [ActionFunction("Support Ticketing Management")]
        public async Task<IActionResult> Index(int? p, int? size)
        {
            string userId = _userManager.GetUserId(User);
            var supporterInfo = await _supportTicketingSupporterService.GetByUserId(userId);

            if (supporterInfo == null)
                return Unauthorized();

            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _supportTicketingRoomService.GetAll(supporterInfo.Id, pageNum, pageSize);

            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "User Ticket Kendo Search")]
        [ActionFunction("Support Ticketing Management", "PagedListRequestModel")]
        public async Task<IActionResult> Index_Search(PagedListRequestModel request)
        {
            string userId = _userManager.GetUserId(User);
            var supporter = await _supportTicketingSupporterService.GetByUserId(userId);

            request = _advancedSearch.ProccessRequest(request, "Id", "desc");
            var data = await _supportTicketingRoomService.GetAll(supporter.Id, request, _advancedSearch.MakeQuery(request.Input, "SupportTicketingListView"));

            ViewData["Data"] = data;
            return PartialView();
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Ticket Detail")]
        [ActionFunction("Support Ticketing Management")]
        public async Task<IActionResult> TicketDetail(string id)
        {
            var data = await _supportTicketingRoomService.GetTicketDetail(id);

            ViewData["UserInfo"] = await _userManager.FindByIdAsync(_userManager.GetUserId(User));

            return View(data);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Get Ticket Detail With Page (Ajax)")]
        [ActionFunction("Support Ticketing Management")]
        public async Task<IActionResult> GetTicketDetialWithPage(string rowId, int? p)
        {
            int pageNum = p ?? 1;
            int skip = (pageNum * 20) - 20;
            ViewData["PageNumber"] = pageNum;
            ViewData["RowId"] = rowId;
            ViewData["UserId"] = _userManager.GetUserId(User);

            var roomId = await _supportTicketingRoomService.GetRoomId(rowId);
            var data = await _supportTicketingMessageService.GetWithPage(roomId, skip);

            return PartialView("_TicketDetail", data);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Save Ticket Text (Ajax)")]
        [ActionFunction("Support Ticketing Management")]
        public async Task<IActionResult> SaveMessage(string message, string roomId)
        {
            var room = await _supportTicketingRoomService.Find(roomId);

            if (room == null)
                return NotFound();

            room.UpdatedAt = DateTime.Now;
            var result = TranslateMessage(await _supportTicketingRoomService.Update(room));

            result.AddRange(await _supportTicketingMessageService.Create(new SupportTicketingMessageViewModel
            {
                Content = message,
                SenderId = _userManager.GetUserId(User),
                SupportTicketingRoomId = room.Id
            }));

            try
            {
                await _unitOfWork.CommitAsync();
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }

            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Save Ticket With Attachment (Ajax)")]
        [ActionFunction("Support Ticketing Management")]
        public async Task<IActionResult> SaveTicketAttachment(IFormFile file, string roomId)
        {
            var userId = _userManager.GetUserId(User);

            //uploading file without size and type limit for now
            var path = Path.Combine(_environment.WebRootPath, "attachments");

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            var fileName = Path.GetRandomFileName() + Path.GetExtension(file.FileName).ToLower();

            using (var stream = new FileStream(Path.Combine(path, fileName), FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var room = await _supportTicketingRoomService.Find(roomId);

            room.UpdatedAt = DateTime.Now;
            var result = TranslateMessage(await _supportTicketingRoomService.Update(room));

            var message = new SupportTicketingMessageViewModel
            {
                Attachment = fileName,
                AttachmentName = file.FileName,
                SupportTicketingRoomId = room.Id,
                SenderId = userId
            };
            result.AddRange(await _supportTicketingMessageService.Create(message));

            try
            {
                await _unitOfWork.CommitAsync();
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }

            return Json(new { downloadLink = Url.Action("TicketAttachment", "Download", new { id = message.RowId }) });
        }
        #endregion

        #region TicketDialog
        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Get Ticket Dialog (Ajax)")]
        [ActionFunction("Support Ticketing Dialog")]
        public async Task<IActionResult> GetTicketDialog()
        {
            var userId = _userManager.GetUserId(User);
            var openTickets = await _supportTicketingRoomService.GetTicketDialogData(userId);

            if (openTickets.Any())
                return PartialView("_TicketListDialog", openTickets);
            else
                return await CreateTicketDialog();

        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Get New Ticket Form For Dialog (Ajax)")]
        [ActionFunction("Support Ticketing Dialog")]
        public async Task<IActionResult> GetNewTicketFormDialog()
        {
            return await CreateTicketDialog();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Save New Ticket From Dialog (Ajax)")]
        [ActionFunction("Support Ticketing Dialog", "NewTicketViewModel")]
        public async Task<IActionResult> SaveNewTicketFromDialog(NewTicketViewModel input)
        {
            if (!ModelState.IsValid)
                return BadRequest(_localizer["The operation was not successful. Details: Form validation error, please review posted data."].ToString());

            long supporterId = await SetTicketSupporter(input.FunctionId, input.SubModuleId);
            if (supporterId == 0)
                return NotFound(_localizer["There is currently no supporter."].ToString());

            string userId = _userManager.GetUserId(User);
            string roomRowId = Guid.NewGuid().ToString();
            try
            {
                var result = TranslateMessage(await _supportTicketingRoomService.SaveNewTicket(input, userId, supporterId, roomRowId, "", ""));
                string defaultMessage = await _supportTicketingTypeService.GetDefaultMessage(input.SupportTicketingTypeId);
                string supporterUserId = await _supportTicketingSupporterService.GetSupporterUserId(supporterId);

                return Json(new { msg = _localizer["Your new ticket has been sent."].ToString(), subject = input.Subject, roomId = roomRowId, defaultMessage = _localizer[defaultMessage].ToString(), receiverId = supporterUserId });
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Ticket Conversation (Ajax)")]
        [ActionFunction("Support Ticketing Dialog")]
        public async Task<IActionResult> GetTicketConversation(string rowId)
        {
            ViewData["UserId"] = _userManager.GetUserId(User);

            return PartialView("_TicketDialog", await _supportTicketingRoomService.GetTicketConversation(rowId, 0));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Ticket Conversation With Page (Ajax)")]
        [ActionFunction("Support Ticketing Dialog")]
        public async Task<IActionResult> GetTicketConversationWithPage(string rowId, int? p)
        {
            int pageNum = p ?? 1;
            int skip = (pageNum * 20) - 20;
            ViewData["PageNumber"] = pageNum;
            ViewData["UserId"] = _userManager.GetUserId(User);
            return PartialView("_TicketDialogWithPage", await _supportTicketingRoomService.GetTicketConversation(rowId, skip));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Close Ticket (Ajax)")]
        [ActionFunction("Support Ticketing Dialog")]
        public async Task<IActionResult> CloseTicketAjax(string rowId)
        {
            var roomInfo = await _supportTicketingRoomService.Find(rowId);
            if (roomInfo == null) return NotFound();

            roomInfo.UpdatedAt = DateTime.Now;
            roomInfo.Status = SupportTicketingStatus.Close;
            roomInfo.EndedByUserId = _userManager.GetUserId(User);

            try
            {
                var result = TranslateMessage(await _supportTicketingRoomService.Update(roomInfo));
                if (!result.Any(a => a.Type == ViewNotificationTypes.error))
                {
                    await _unitOfWork.CommitAsync();
                }
                return Json(new { msg = _localizer["Your ticket has been closed."].ToString(), status = "success" });
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }
        #endregion

        #region MyTickets
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "My Tickets")]
        [ActionFunction("My Tickets")]
        public async Task<IActionResult> MyTickets(byte? status, int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _supportTicketingRoomService.GetUserTickets(_userManager.GetUserId(User), status, pageNum, pageSize);
            ViewData["Status"] = status;
            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "My Tickets Search")]
        [ActionFunction("My Tickets", "PagedListRequestModel")]
        public async Task<IActionResult> MyTickets_Search(PagedListRequestModel request, byte? status)
        {
            string userId = _userManager.GetUserId(User);

            request = _advancedSearch.ProccessRequest(request, "Id", "desc");
            var data = await _supportTicketingRoomService.GetUserTickets(userId, status, request, _advancedSearch.MakeQuery(request.Input, "UserSupportTicketingView"));

            ViewData["Data"] = data;
            ViewData["Status"] = status;
            return PartialView();
        }

        [HttpGet]
        [Display(Name = "Create New Ticket")]
        public async Task<IActionResult> CreateNewTicket()
        {
            ViewData["Types"] = await _supportTicketingTypeService.GetValidTypes();
            var subModules = await _systemSubModuleService.GetHasFunction();
            ViewData["SubModules"] = subModules;
            ViewData["Functions"] = await _systemFunctionService.GetBySubModuleId(subModules.First().Id);

            return View("NewTicket");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create New Ticket")]
        [ActionFunction("My Tickets", "NewTicketViewModel")]
        public async Task<IActionResult> CreateNewTicket(NewTicketViewModel input)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(Request.Headers["Referer"].ToString());
            }

            string attachmentName = "";
            string attachmentRealName = "";
            string userId = _userManager.GetUserId(User);
            //getting the free supporter
            long supporterId = await SetTicketSupporter(input.FunctionId, input.SubModuleId);

            if (supporterId == 0)
                return NotFound(_localizer["There is currently no supporter"].ToString());
            
            //uploading attachment
            if (input.Attachment != null)
            {
                //uploading file without size and type limit for now
                var path = Path.Combine(_environment.WebRootPath, "attachments");

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                var fileName = Path.GetRandomFileName() + Path.GetExtension(input.Attachment.FileName).ToLower();

                using var stream = new FileStream(Path.Combine(path, fileName), FileMode.Create);
                await input.Attachment.CopyToAsync(stream);

                attachmentName = fileName;
                attachmentRealName = input.Attachment.FileName;
            }

            string roomRowId = Guid.NewGuid().ToString();
            try
            {
                var result = TranslateMessage(await _supportTicketingRoomService.SaveNewTicket(input, userId, supporterId, roomRowId, attachmentName, attachmentRealName));
                result.Add(SuccessMessage());
                TempData.Put("NotificationList", result);

                return RedirectToAction(nameof(MyTickets), new { status = (byte)SupportTicketingStatus.Open });
            }
            catch (Exception e)
            {
                var result = new List<PresentationNotifierModel>();
                result.Add(ExceptionMessage(e.Message));
                TempData.Put("NotificationList", result);
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Close Ticket")]
        [ActionFunction("My Tickets")]
        public async Task<IActionResult> CloseTicket(string id)
        {
            var roomInfo = await _supportTicketingRoomService.Find(id);
            if (roomInfo == null) return NotFound();

            roomInfo.UpdatedAt = DateTime.Now;
            roomInfo.Status = SupportTicketingStatus.Close;
            roomInfo.EndedByUserId = _userManager.GetUserId(User);

            var result = TranslateMessage(await _supportTicketingRoomService.Update(roomInfo));
            try
            {
                await _unitOfWork.CommitAsync();
                result.Add(SuccessMessage());
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }
            TempData.Put("NotificationList", result);
            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

        #region Supporters
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Ticket Supporters")]
        [ActionFunction("Ticket Supporters")]
        public async Task<IActionResult> Supporters(int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _supportTicketingSupporterService.GetSupporterList(pageNum, pageSize);
            return View();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Ticket Supporters Search")]
        [ActionFunction("Ticket Supporters", "PagedListRequestModel")]
        public async Task<IActionResult> Supporters_Search(PagedListRequestModel request)
        {
            request = _advancedSearch.ProccessRequest(request, "Id", "desc");
            var data = await _supportTicketingSupporterService.GetSupporterList(request, _advancedSearch.MakeQuery(request.Input, "SupporterListView"));

            ViewData["Data"] = data;
            return PartialView();
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Supporter History")]
        [ActionFunction("Ticket Supporters")]
        public async Task<IActionResult> SupporterHistory(string rowId)
        {
            return PartialView("_SupporterHistory", await _supportTicketingSupporterService.GetSupporterHistory(rowId));
        }

        //[HttpGet]
        //[ActionType(SystemRouteTypes.Execute)]
        //[Display(Name = "Filter Users By AutoComplete")]
        //[ActionFunction("System User Management")]
        //public async Task<JsonResult> FilterUsers(string text)
        //{
        //    var data = await _userManager.Users.Where(a => (a.Firstname + " " + a.Lastname).Contains(text)).Select(a => new
        //    {
        //        Id = a.Id,
        //        Name = a.Firstname + " " + a.Lastname
        //    }).ToListAsync();
        //    return Json(data);
        //}

        [HttpGet]
        [Display(Name = "Create Supporter")]
        public async Task<IActionResult> CreateSupporter()
        {
            ViewData["Users"] = await _userManager.Users.Select(a => new SystemUserRolesViewModel
            {
                Id = a.Id,
                Name = a.Firstname + " " + a.Lastname
            }).ToListAsync();

            return View("~/Views/SupportTicketing/Create/Supporter.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Supporter")]
        [ActionFunction("Ticket Supporters", "CreateSupporterViewModel")]
        public async Task<IActionResult> CreateSupporter(CreateSupporterViewModel s)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var result = new List<PresentationNotifierModel>();

            try
            {
                result = TranslateMessage(await _supportTicketingSupporterService.CreateSupporterCustom(s));
                if (!result.Any(a => a.Type == ViewNotificationTypes.error))
                    result.Add(SuccessMessage());
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }

            TempData.Put("NotificationList", result);
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Supporter")]
        [ActionFunction("Ticket Supporters")]
        public async Task<IActionResult> EditSupporter(string id)
        {
            ViewData["Users"] = await _userManager.Users.Select(a => new SystemUserRolesViewModel
            {
                Id = a.Id,
                Name = a.Firstname + " " + a.Lastname
            }).ToListAsync();

            return View("~/Views/SupportTicketing/Edit/Supporter.cshtml", await _supportTicketingSupporterService.GetEditData(id));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Supporter")]
        [ActionFunction("Ticket Supporters", "EditSupporterViewModel")]
        public async Task<IActionResult> EditSupporter(EditSupporterViewModel s)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var result = TranslateMessage(await _supportTicketingSupporterService.EditSupporterCustom(s));
            if (!result.Any(a => a.Type == ViewNotificationTypes.error))
                try
                {
                    await _unitOfWork.CommitAsync(); 
                    result.Add(SuccessMessage());
                    TempData.Put("NotificationList", result);
                    return RedirectToAction(nameof(Supporters));
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                }

            TempData.Put("NotificationList", result);
            return RedirectToAction(nameof(Supporters));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Delete Supporter")]
        [ActionFunction("Ticket Supporters")]
        public async Task<IActionResult> DropSupporter(string id)
        {
            var result = TranslateMessage(await _supportTicketingSupporterService.DropSupporter(id));
            if (!result.Any(a => a.Type == ViewNotificationTypes.error))
                try
                {
                    await _unitOfWork.CommitAsync();
                    result.Add(SuccessMessage());
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                }

            TempData.Put("NotificationList", result);

            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

        #region SupportTicketingType
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Ticket Types")]
        [ActionFunction("Support Ticketing Types")]
        public async Task<IActionResult> TypeManagement(int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _supportTicketingTypeService.GetAll(pageNum, pageSize);
            return View();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Ticket Types Search")]
        [ActionFunction("Support Ticketing Types", "PagedListRequestModel")]
        public async Task<IActionResult> TypeManagement_Search(PagedListRequestModel request)
        {
            request = _advancedSearch.ProccessRequest(request, "Id", "desc");
            var data = await _supportTicketingTypeService.GetAll(request, _advancedSearch.MakeQuery(request.Input, "SupportTicketingType"));

            ViewData["Data"] = data;
            return PartialView();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Ticket Type")]
        [ActionFunction("Support Ticketing Types", "SupportTicketingTypeViewModel")]
        public async Task<IActionResult> CreateType(SupportTicketingTypeViewModel s)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var result = TranslateMessage(await _supportTicketingTypeService.Create(s));

            if (!result.Any(a => a.Type == ViewNotificationTypes.error))
                try
                {
                    await _unitOfWork.CommitAsync();
                    result.Add(SuccessMessage());
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                }
            TempData.Put("NotificationList", result);

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Ticket Type")]
        [ActionFunction("Support Ticketing Types")]
        public async Task<IActionResult> EditType(string rowId)
        {
            return PartialView("~/Views/SupportTicketing/Edit/Type.cshtml", await _supportTicketingTypeService.Find(rowId));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Ticket Type")]
        [ActionFunction("Support Ticketing Types", "SupportTicketingTypeViewModel")]
        public async Task<IActionResult> EditType(SupportTicketingTypeViewModel s)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var result = TranslateMessage(await _supportTicketingTypeService.Update(s));

            if (!result.Any(a => a.Type == ViewNotificationTypes.error))
                try
                {
                    await _unitOfWork.CommitAsync();
                    result.Add(SuccessMessage());
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                }
            TempData.Put("NotificationList", result);
            return RedirectToAction(nameof(TypeManagement));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Delete Ticket Type")]
        [ActionFunction("Support Ticketing Types")]
        public async Task<IActionResult> DropType(string id)
        {
            var result = TranslateMessage(await _supportTicketingTypeService.DropType(id));

            if (!result.Any(a => a.Type == ViewNotificationTypes.error))
                try
                {
                    await _unitOfWork.CommitAsync();
                    result.Add(SuccessMessage());
                }
                catch (Exception e)
                {
                    result.Add(ExceptionMessage(e.Message));
                }
            TempData.Put("NotificationList", result);
            return RedirectToAction(nameof(TypeManagement));
        }
        #endregion

        private async Task<long> SetTicketSupporter(long FunctionId, long SubModuleId)
        {
            var supporters = await _supportTicketingSupporterAccessService.GetByFunctionId(FunctionId, SubModuleId);
            if (supporters.Count == 0)
                return 0L;

            if (supporters.Count == 1)
                return supporters.Single().SupporterId;

            if (supporters.Count > 1)
            {
                var openTickets = await _supportTicketingRoomService.GetOpenTickets(supporters.Select(a => a.Id).ToList());

                return openTickets.OrderBy(a => a.Count).First().SupporterId;
            }
            return 0L;
        }

        private async Task<PartialViewResult> CreateTicketDialog()
        {
            ViewData["Types"] = await _supportTicketingTypeService.GetValidTypes();
            var subModules = await _systemSubModuleService.GetHasFunction();
            ViewData["SubModules"] = subModules;
            ViewData["Functions"] = await _systemFunctionService.GetBySubModuleId(subModules.First().Id);

            return PartialView("_CreateTicketDialog");
        }
    }
}
