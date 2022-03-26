using Helpers;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MES.Domain.Models;
using MES.Infra.Data.Context;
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
using System.Globalization;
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

namespace MES.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class SupportTicketingController : BaseController
    {
        private readonly ApplicationDbContext db;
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

        public SupportTicketingController(ApplicationDbContext context, IWebHostEnvironment environment, GenerateViewNotification notification, UserManager<ApplicationUser> userManager, IStringLocalizer<MessageResource> localizer, ISupportTicketingTypeService supportTicketingTypeService, ISupportTicketingRoomService supportTicketingRoomService, ISupportTicketingMessageService supportTicketingMessageService, ISupportTicketingSupporterService supportTicketingSupporterService, ISupportTicketingSupporterAccessService supportTicketingSupporterAccessService, IUnitOfWork unitOfWork, ISystemSubModuleService systemSubModuleService, ISystemFunctionService systemFunctionService)
        {
            db = context;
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
        }

        #region Management (For Supporter)
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "User Ticket List")]
        [ActionFunction("Support Ticketing Management")]
        public async Task<IActionResult> Index()
        {
            string userId = _userManager.GetUserId(User);
            var supporterInfo = await _supportTicketingSupporterService.GetByUserId(userId);

            if (supporterInfo == null)
                return Unauthorized();

            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "User Ticket Kendo Grid")]
        [ActionFunction("Support Ticketing Management")]
        public async Task<IActionResult> Index_Read([DataSourceRequest] DataSourceRequest request)
        {
            string userId = _userManager.GetUserId(User);
            var supporter = await db.SupportTicketingSupporter.FirstAsync(a => a.UserId.Equals(userId));

            var data = from a in db.SupportTicketingRoom
                       join b in db.ApplicationUser on a.StartedByUserId equals b.Id
                       join c in db.SystemSubModule on a.SubModuleId equals c.Id
                       join d in db.SystemFunction on a.FunctionId equals d.Id
                       join e in db.SupportTicketingType on a.SupportTicketingTypeId equals e.Id
                       where a.SupporterId.Equals(supporter.Id)
                       select new SupportTicketingListVM
                       {
                           UpdatedAt = a.UpdatedAt,
                           FunctionName = d.Name,
                           RowId = a.RowId,
                           StarterName = b.Firstname + " " + b.Lastname,
                           Status = a.Status,
                           Subject = a.Subject,
                           SubModuleName = c.Name,
                           TicketCode = a.TicketCode,
                           SupportTicketingTypeId = a.SupportTicketingTypeId,
                           SupportTicketingTypeTitle = e.Title
                       };

            return Json(await data.AsNoTracking().OrderByDescending(a => a.UpdatedAt).ThenBy(a => a.Status).ToDataSourceResultAsync(request));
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
        [ActionFunction("Support Ticketing Dialog")]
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
        public IActionResult MyTickets(byte? status)
        {
            ViewData["Status"] = status;
            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "My Tickets Kendo Grid")]
        [ActionFunction("My Tickets")]
        public async Task<IActionResult> MyTickets_Read([DataSourceRequest] DataSourceRequest request, byte? status)
        {
            string userId = _userManager.GetUserId(User);

            var data = from a in db.SupportTicketingRoom
                       join b in db.SupportTicketingSupporter on a.SupporterId equals b.Id
                       join c in db.SystemSubModule on a.SubModuleId equals c.Id
                       join d in db.SystemFunction on a.FunctionId equals d.Id
                       join e in db.SupportTicketingType on a.SupportTicketingTypeId equals e.Id
                       where a.StartedByUserId.Equals(userId)
                       select new MyTicketListVM
                       {
                           FunctionName = d.Name,
                           RowId = a.RowId,
                           Status = a.Status,
                           Subject = a.Subject,
                           SubModuleName = c.Name,
                           SupporterNickName = b.NickName,
                           SupportTicketingTypeId = a.SupportTicketingTypeId,
                           SupportTicketingTypeTitle = e.Title,
                           TicketCode = a.TicketCode,
                           UpdatedAt = a.UpdatedAt
                       };

            if (status.HasValue)
                data = data.Where(a => a.Status.Equals(status.Value));

            return Json(await data.AsNoTracking().OrderByDescending(a => a.UpdatedAt).ThenBy(a => a.Status).ToDataSourceResultAsync(request));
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
        [ActionFunction("My Tickets")]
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
        public IActionResult Supporters()
        {
            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Ticket Supporters Kendo Grid")]
        [ActionFunction("Ticket Supporters")]
        public async Task<IActionResult> Supporters_Read([DataSourceRequest] DataSourceRequest request)
        {
            var data = from a in db.SupportTicketingSupporter
                       join b in db.ApplicationUser on a.UserId equals b.Id
                       where !a.ValidTo.HasValue
                       select new SupporterListVM
                       {
                           FullName = b.Firstname + " " + b.Lastname,
                           UserId = b.Id,
                           NickName = a.NickName,
                           RowId = a.RowId,
                           ValidFrom = a.ValidFrom,
                           ValidTo = a.ValidTo
                       };

            return Json(await data.AsNoTracking().OrderBy(a => a.FullName).ToDataSourceResultAsync(request));
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Supporter History")]
        [ActionFunction("Ticket Supporters")]
        public async Task<IActionResult> SupporterHistory(string rowId)
        {
            return PartialView("_SupporterHistory", await _supportTicketingSupporterService.GetSupporterHistory(rowId));
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Filter Users By AutoComplete")]
        [ActionFunction("System User Management")]
        public async Task<JsonResult> FilterUsers(string text)
        {
            var data = await _userManager.Users.Where(a => (a.Firstname + " " + a.Lastname).Contains(text)).Select(a => new
            {
                Id = a.Id,
                Name = a.Firstname + " " + a.Lastname
            }).ToListAsync();
            return Json(data);
        }

        [HttpGet]
        [Display(Name = "Create Supporter")]
        public IActionResult CreateSupporter()
        {
            return View("~/Views/SupportTicketing/Create/Supporter.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Supporter")]
        [ActionFunction("Ticket Supporters")]
        public async Task<IActionResult> CreateSupporter(CreateSupporterViewModel s)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return View("~/Views/SupportTicketing/Create/Supporter.cshtml");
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
            return View("~/Views/SupportTicketing/Create/Supporter.cshtml");
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Supporter")]
        [ActionFunction("Ticket Supporters")]
        public async Task<IActionResult> EditSupporter(string id)
        {
            return View("~/Views/SupportTicketing/Edit/Supporter.cshtml", await _supportTicketingSupporterService.GetEditData(id));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Supporter")]
        [ActionFunction("Ticket Supporters")]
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
        public async Task<IActionResult> DropSupporter(string rowId)
        {
            var result = TranslateMessage(await _supportTicketingSupporterService.DropSupporter(rowId));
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
        public IActionResult TypeManagement()
        {
            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Ticket Types Kendo Grid")]
        [ActionFunction("Support Ticketing Types")]
        public async Task<IActionResult> TypeManagement_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(await db.SupportTicketingType.AsNoTracking().Where(a => !a.ValidTo.HasValue).OrderBy(a => a.Title).ToDataSourceResultAsync(request));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Ticket Type")]
        [ActionFunction("Support Ticketing Types")]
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
        [ActionFunction("Support Ticketing Types")]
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
