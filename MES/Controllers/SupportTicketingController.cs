using Helpers;
using MES.Extenstions;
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

namespace MES.Controllers
{
    [Authorize]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class SupportTicketingController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IWebHostEnvironment _environment;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<MessageResource> _localizer;
        private readonly string culture = CultureInfo.CurrentCulture.Name;

        public SupportTicketingController(ApplicationDbContext context, IWebHostEnvironment environment, GenerateViewNotification notification, UserManager<ApplicationUser> userManager, IStringLocalizer<MessageResource> localizer)
        {
            db = context;
            _environment = environment;
            _notification = notification;
            _userManager = userManager;
            _localizer = localizer;
        }

        #region Management (For Supporter)
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "User Ticket List")]
        [ActionFunction("Support Ticketing Management")]
        public async Task<IActionResult> Index()
        {
            string userId = _userManager.GetUserId(User);
            var supporterInfo = await db.SupportTicketingSupporter.AsNoTracking().FirstOrDefaultAsync(a => a.UserId.Equals(userId));

            if (supporterInfo == null)
                return Unauthorized();

            return View();
        }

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
            var data = await (from a in db.SupportTicketingRoom
                              join b in db.SystemFunction on a.FunctionId equals b.Id
                              join c in db.SupportTicketingType on a.SupportTicketingTypeId equals c.Id
                              where a.RowId.Equals(id)
                              select new SupportTicketingDetailVM
                              {
                                  CreatedAt = a.CreatedAt,
                                  UpdatedAt = a.UpdatedAt,
                                  FunctionName = b.Name,
                                  Id = a.Id,
                                  RowId = a.RowId,
                                  Status = a.Status,
                                  Subject = a.Subject,
                                  TicketCode = a.TicketCode,
                                  SupporterId = a.SupporterId,
                                  SupportTicketingTypeId = a.SupportTicketingTypeId,
                                  SupportTicketingTypeTitle = c.Title,
                                  StartedByUserId = a.StartedByUserId
                              }).AsNoTracking().FirstOrDefaultAsync();

            if (data == null)
                return NotFound();

            data.Messages = await db.SupportTicketingMessage.Include(a => a.ApplicationUser).AsNoTracking().Where(a => a.SupportTicketingRoomId.Equals(data.Id)).Select(a => new SupportTicketingDetailMessageVM
            {
                Attachment = a.Attachment,
                AttachmentName = a.AttachmentName,
                Id = a.Id,
                Content = a.Content,
                SupportTicketingRoomId = a.SupportTicketingRoomId,
                CreatedAt = a.CreatedAt,
                RowId = a.RowId,
                SenderId = a.SenderId,
                SenderName = a.ApplicationUser.Firstname + " " + a.ApplicationUser.Lastname
            }).OrderByDescending(a => a.CreatedAt).Take(20).ToListAsync();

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

            var roomId = await db.SupportTicketingRoom.AsNoTracking().Where(a => a.RowId.Equals(rowId)).Select(a => a.Id).FirstAsync();
            var data = await db.SupportTicketingMessage.Include(a => a.ApplicationUser).AsNoTracking().Where(a => a.SupportTicketingRoomId.Equals(roomId)).Select(a => new SupportTicketingDetailMessageVM
            {
                Attachment = a.Attachment,
                AttachmentName = a.AttachmentName,
                Id = a.Id,
                Content = a.Content,
                SupportTicketingRoomId = a.SupportTicketingRoomId,
                CreatedAt = a.CreatedAt,
                RowId = a.RowId,
                SenderId = a.SenderId,
                SenderName = a.ApplicationUser.Firstname + " " + a.ApplicationUser.Lastname
            }).OrderByDescending(a => a.CreatedAt).Skip(skip).Take(20).ToListAsync();

            return PartialView("_TicketDetail", data);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Save Ticket Text (Ajax)")]
        [ActionFunction("Support Ticketing Management")]
        public async Task<IActionResult> SaveMessage(string message, string roomId)
        {
            var room = await db.SupportTicketingRoom.FirstOrDefaultAsync(a => a.RowId.Equals(roomId));

            if (room == null)
                return NotFound();

            room.UpdatedAt = DateTime.Now;

            db.Add(new SupportTicketingMessage
            {
                Content = message,
                SenderId = _userManager.GetUserId(User),
                SupportTicketingRoomId = room.Id
            });

            try
            {
                await db.SaveChangesAsync();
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

            var room = await db.SupportTicketingRoom.FirstOrDefaultAsync(a => a.RowId.Equals(roomId));

            room.UpdatedAt = DateTime.Now;

            var message = new SupportTicketingMessage
            {
                Attachment = fileName,
                AttachmentName = file.FileName,
                SupportTicketingRoomId = room.Id,
                SenderId = userId
            };
            db.Add(message);

            try
            {
                await db.SaveChangesAsync();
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
            var supporterId = await db.SupportTicketingSupporter.AsNoTracking().Where(a => a.UserId.Equals(userId)).Select(a => a.Id).FirstOrDefaultAsync();

            var openTickets = await db.SupportTicketingRoom.AsNoTracking()
                .Where(a => (a.StartedByUserId.Equals(userId) || a.SupporterId.Equals(supporterId)) && a.Status.Equals((byte)SupportTicketingStatus.Open))
                .Select(a => new TicketListDialogVM { RowId = a.RowId, Subject = a.Subject, UpdatedAt = a.UpdatedAt })
                .OrderByDescending(a => a.UpdatedAt).ToListAsync();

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
        public async Task<IActionResult> SaveNewTicketFromDialog(NewTicketVM input)
        {
            if (!ModelState.IsValid)
                return BadRequest(_localizer["The operation was not successful. Details: Form validation error, please review posted data."].ToString());

            long supporterId = await SetTicketSupporter(input.FunctionId, input.SubModuleId);
            if (supporterId == 0)
                return NotFound();

            string userId = _userManager.GetUserId(User);

            var ticketRoom = new SupportTicketingRoom
            {
                FunctionId = input.FunctionId,
                StartedByUserId = userId,
                Status = (byte)SupportTicketingStatus.Open,
                SubModuleId = input.SubModuleId,
                SupporterId = supporterId,
                Subject = input.Subject,
                SupportTicketingTypeId = input.SupportTicketingTypeId,
                TicketCode = "To Do"
            };

            ticketRoom.SupportTicketingMessages_SupportTicketingRoomId = new List<SupportTicketingMessage>
            {
                new SupportTicketingMessage
                {
                    SupportTicketingRoomId = ticketRoom.Id,
                    Content = input.Content,
                    SenderId = userId
                }
            };

            db.Add(ticketRoom);

            try
            {
                await db.SaveChangesAsync();
                string defaultMessage = await db.SupportTicketingType.AsNoTracking().Where(a => a.Id.Equals(input.SupportTicketingTypeId)).Select(a => a.DefaultMessage).FirstAsync();
                string supporterUserId = await db.SupportTicketingSupporter.AsNoTracking().Where(a => a.Id.Equals(ticketRoom.SupporterId)).Select(a => a.UserId).FirstAsync();

                return Json(new { msg = _localizer["Your new ticket has been sent."].ToString(), subject = input.Subject, roomId = ticketRoom.RowId, defaultMessage = _localizer[defaultMessage].ToString(), receiverId = supporterUserId });
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
        }

        [HttpPost]
        [Display(Name = "Ticket Conversation (Ajax)")]
        public async Task<IActionResult> GetTicketConversation(string rowId)
        {
            var roomInfo = await db.SupportTicketingRoom.Include(a => a.SupportTicketingType).Include(a => a.Supporter).FirstOrDefaultAsync(a => a.RowId.Equals(rowId));
            ViewData["RoomInfo"] = roomInfo;
            ViewData["UserId"] = _userManager.GetUserId(User);
            var query = db.SupportTicketingMessage.AsNoTracking().Where(a => a.SupportTicketingRoomId.Equals(roomInfo.Id));
            ViewData["TotalItemCount"] = query.Count();
            return PartialView("_TicketDialog", await query.OrderByDescending(a => a.CreatedAt).Take(20).ToListAsync());
        }

        [HttpPost]
        [Display(Name = "Ticket Conversation With Page (Ajax)")]
        public async Task<IActionResult> GetTicketConversationWithPage(string rowId, int? p)
        {
            int pageNum = p ?? 1;
            int skip = (pageNum * 20) - 20;
            ViewData["PageNumber"] = pageNum;

            var roomInfo = await db.SupportTicketingRoom.FirstOrDefaultAsync(a => a.RowId.Equals(rowId));
            ViewData["RoomRowId"] = roomInfo.RowId;
            ViewData["UserId"] = _userManager.GetUserId(User);
            return PartialView("_TicketDialogWithPage", await db.SupportTicketingMessage.AsNoTracking().Where(a => a.SupportTicketingRoomId.Equals(roomInfo.Id)).OrderByDescending(a => a.CreatedAt).Skip(skip).Take(20).ToListAsync());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Close Ticket (Ajax)")]
        [ActionFunction("Support Ticketing Dialog")]
        public async Task<IActionResult> CloseTicketAjax(string rowId)
        {
            var roomInfo = await db.SupportTicketingRoom.FirstOrDefaultAsync(a => a.RowId.Equals(rowId));
            if (roomInfo == null) return NotFound();

            roomInfo.UpdatedAt = DateTime.Now;
            roomInfo.Status = SupportTicketingStatus.Close;
            roomInfo.EndedByUserId = _userManager.GetUserId(User);

            db.Update(roomInfo);

            try
            {
                await db.SaveChangesAsync();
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
        public async Task<IActionResult> NewTicket()
        {
            ViewData["Types"] = await db.SupportTicketingType.AsNoTracking().Where(a => !a.ValidTo.HasValue).ToListAsync();
            var subModules = await db.SystemSubModule.AsNoTracking().OrderBy(a => a.Name).ToListAsync();
            ViewData["SubModules"] = subModules;
            ViewData["Functions"] = await db.SystemFunction.AsNoTracking().Where(a => a.SubModuleId.Equals(subModules.First().Id)).OrderBy(a => a.Name).ToListAsync();

            return View();
        }

        [HttpPost]
        [Display(Name = "Get Function List As Json (Ajax)")]
        public async Task<JsonResult> GetFunctionListJson(long subModuleId)
        {
            var functions = await db.SystemFunction.AsNoTracking().Where(a => a.SubModuleId.Equals(subModuleId)).Select(a => new
            {
                title = a.Name + " | " + a.Code,
                id = a.Id
            }).ToListAsync();

            return Json(functions);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create New Ticket")]
        [ActionFunction("My Tickets")]
        public async Task<IActionResult> CreateNewTicket(NewTicketVM input)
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
                return NotFound();
            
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

            var ticketRoom = new SupportTicketingRoom
            {
                FunctionId = input.FunctionId,
                StartedByUserId = userId,
                Status = (byte)SupportTicketingStatus.Open,
                SubModuleId = input.SubModuleId,
                SupporterId = supporterId,
                Subject = input.Subject,
                SupportTicketingTypeId = input.SupportTicketingTypeId,
                TicketCode = "To Do"
            };

            ticketRoom.SupportTicketingMessages_SupportTicketingRoomId = new List<SupportTicketingMessage>
            {
                new SupportTicketingMessage
                {
                    SupportTicketingRoomId = ticketRoom.Id,
                    Content = input.Content,
                    SenderId = userId,
                    Attachment = attachmentName,
                    AttachmentName = attachmentRealName
                }
            };

            db.Add(ticketRoom);

            try
            {
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
                return RedirectToAction(nameof(MyTickets), new { status = (byte)SupportTicketingStatus.Open });
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }

            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Close Ticket")]
        [ActionFunction("My Tickets")]
        public async Task<IActionResult> CloseTicket(string id)
        {
            var roomInfo = await db.SupportTicketingRoom.FirstOrDefaultAsync(a => a.RowId.Equals(id));
            if (roomInfo == null) return NotFound();

            roomInfo.UpdatedAt = DateTime.Now;
            roomInfo.Status = SupportTicketingStatus.Close;
            roomInfo.EndedByUserId = _userManager.GetUserId(User);

            db.Update(roomInfo);

            try
            {
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }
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
            var item = await db.SupportTicketingSupporter.AsNoTracking().FirstAsync(a => a.RowId.Equals(rowId));
            return PartialView("_SupporterHistory", await db.SupportTicketingSupporter.AsNoTracking().Where(a => a.ValidTo.HasValue && a.UserId.Equals(item.UserId)).AsNoTracking().OrderBy(a => a.ValidFrom).ToListAsync());
        }

        [HttpGet]
        [Display(Name = "Filter Users By AutoComplete")]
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

        public async Task<IActionResult> FunctionTree_Read([DataSourceRequest] DataSourceRequest request)
        {
            var languageId = await db.SystemLanguage.AsNoTracking().Where(a => a.Name.Equals(culture)).Select(a => a.Id).SingleAsync();

            var subModules = await (from a in db.SystemSubModule
                                    join b in db.SystemTranslate on a.Name equals b.Key into c
                                    from d in c.DefaultIfEmpty()
                                    where d == null ? true : d.LanguageId.Value.Equals(languageId) && d.Type.Equals((byte)SystemTranslateTypes.ViewsAndContents)
                                    select new CreateSupporterFunctionTreeVM
                                    {
                                        Code = a.Code,
                                        Id = a.Id,
                                        ParentId = 0,
                                        Title = a.Name,
                                        TranslatedTitle = string.IsNullOrEmpty(d.Value) ? "---" : d.Value
                                    }).AsNoTracking().ToListAsync();

            int counter = -1;
            foreach (var item in subModules)
            {
                item.Row = item.Id;
                item.Id = counter;
                counter--;
            }

            var functions = await (from a in db.SystemFunction
                                   join b in db.SystemTranslate on a.Name equals b.Key
                                   where b.LanguageId.Value.Equals(languageId) && b.Type.Equals((byte)SystemTranslateTypes.Function)
                                   select new CreateSupporterFunctionTreeVM
                                   {
                                       Code = a.Code,
                                       Id = a.Id,
                                       ParentId = a.SubModuleId,
                                       Title = a.Name,
                                       TranslatedTitle = string.IsNullOrEmpty(b.Value) ? "---" : b.Value
                                   }).AsNoTracking().ToListAsync();

            foreach (var item in functions)
            {
                var subId = subModules.Single(a => a.Row.Equals(item.ParentId)).Id;
                item.ParentId = subId;
            }

            List<CreateSupporterFunctionTreeVM> data = new();
            data.AddRange(subModules);
            data.AddRange(functions);

            return Json(await data.OrderBy(a => a.ParentId).ThenBy(a => a.Title).ToDataSourceResultAsync(request));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Supporter")]
        [ActionFunction("Ticket Supporters")]
        public async Task<IActionResult> CreateSupporter(CreateSupporterVM s)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return View("~/Views/SupportTicketing/Create/Supporter.cshtml");
            }

            var user = await _userManager.FindByIdAsync(s.UserId);

            if (user == null) NotFound();

            if (string.IsNullOrWhiteSpace(s.NickName))
                s.NickName = user.Firstname + " " + user.Lastname;

            var supporter = new SupportTicketingSupporter
            {
                NickName = s.NickName,
                UserId = s.UserId
            };

            supporter.SupportTicketingSupporterAccesses_SupporterId = new List<SupportTicketingSupporterAccess>();

            var functionIdList = s.FunctionIds.Split(',').Select(long.Parse).ToList();

            var functions = await db.SystemFunction.AsNoTracking().Where(a => functionIdList.Contains(a.Id)).Select(a => new { a.Id, a.SubModuleId }).ToListAsync();
            foreach (var func in functions)
            {
                supporter.SupportTicketingSupporterAccesses_SupporterId.Add(new SupportTicketingSupporterAccess
                {
                    FunctionId = func.Id,
                    SubModuleId = func.SubModuleId,
                    SupporterId = supporter.Id
                });
            }

            db.Add(supporter);

            try
            {
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
                return RedirectToAction(nameof(Supporters));
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }

            return View("~/Views/SupportTicketing/Create/Supporter.cshtml");
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Supporter")]
        [ActionFunction("Ticket Supporters")]
        public async Task<IActionResult> EditSupporter(string id)
        {
            return View("~/Views/SupportTicketing/Edit/Supporter.cshtml", await db.SupportTicketingSupporter.Include(a => a.ApplicationUser).AsNoTracking().Select(a => new EditSupporterVM
            {
                RowId = a.RowId,
                NickName = a.NickName,
                UserId = a.UserId,
                FullName = a.ApplicationUser.Firstname + " " + a.ApplicationUser.Lastname
            }).FirstAsync(a => a.RowId.Equals(id)));
        }

        public async Task<IActionResult> FunctionTreeEdit_Read([DataSourceRequest] DataSourceRequest request, string rowId)
        {
            var supporterId = await db.SupportTicketingSupporter.AsNoTracking().Where(a => a.RowId.Equals(rowId)).Select(a => a.Id).FirstAsync();
            var supporterAccessList = await db.SupportTicketingSupporterAccess.AsNoTracking().Where(a => a.SupporterId.Equals(supporterId) && !a.ValidTo.HasValue).Select(a => new { a.SubModuleId, a.FunctionId }).ToListAsync();

            var languageId = await db.SystemLanguage.AsNoTracking().Where(a => a.Name.Equals(culture)).Select(a => a.Id).SingleAsync();

            var subModules = await (from a in db.SystemSubModule
                                    join b in db.SystemTranslate on a.Name equals b.Key into c
                                    from d in c.DefaultIfEmpty()
                                    where d == null ? true : d.LanguageId.Value.Equals(languageId) && d.Type.Equals((byte)SystemTranslateTypes.ViewsAndContents)
                                    select new EditSupporterFunctionTreeVM
                                    {
                                        Code = a.Code,
                                        Id = a.Id,
                                        ParentId = 0,
                                        Title = a.Name,
                                        IsSelected = false,
                                        TranslatedTitle = string.IsNullOrEmpty(d.Value) ? "---" : d.Value
                                    }).AsNoTracking().ToListAsync();

            int counter = -1;
            foreach (var item in subModules.AsParallel())
            {
                item.Row = item.Id;
                item.Id = counter;
                counter--;
            }

            var functions = await (from a in db.SystemFunction
                                   join b in db.SystemTranslate on a.Name equals b.Key
                                   where b.LanguageId.Value.Equals(languageId) && b.Type.Equals((byte)SystemTranslateTypes.Function)
                                   select new EditSupporterFunctionTreeVM
                                   {
                                       Code = a.Code,
                                       Id = a.Id,
                                       ParentId = a.SubModuleId,
                                       Title = a.Name,
                                       Row = a.SubModuleId,
                                       IsSelected = supporterAccessList.Select(a => a.FunctionId).Contains(a.Id),
                                       TranslatedTitle = string.IsNullOrEmpty(b.Value) ? "---" : b.Value
                                   }).AsNoTracking().ToListAsync();

            foreach (var item in functions.AsParallel())
            {
                var subId = subModules.Single(a => a.Row.Equals(item.ParentId)).Id;
                item.ParentId = subId;
            }

            foreach (var item in subModules.AsParallel())
            {
                item.IsSelected = functions.Where(a => a.Row.Equals(item.Row)).Count() == supporterAccessList.Where(a => a.SubModuleId.Equals(item.Row)).Count();
                item.IsSelected = functions.Where(a => a.Row.Equals(item.Row)).Any() && item.IsSelected;
            }

            List<EditSupporterFunctionTreeVM> data = new();
            data.AddRange(subModules);
            data.AddRange(functions);

            return Json(await data.OrderBy(a => a.ParentId).ThenBy(a => a.Title).ToDataSourceResultAsync(request));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Supporter")]
        [ActionFunction("Ticket Supporters")]
        public async Task<IActionResult> EditSupporter(EditSupporterVM s)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var supporter = await db.SupportTicketingSupporter.FirstAsync(a => a.RowId.Equals(s.RowId));
            var supporterAccessList = await db.SupportTicketingSupporterAccess.Where(a => a.SupporterId.Equals(supporter.Id) && !a.ValidTo.HasValue).ToListAsync();

            bool isUserChanged = false;
            if (supporter.UserId != s.UserId)
                isUserChanged = true;

            var functionIdList = s.FunctionIds.Split(',').Select(long.Parse).ToList();

            bool isFunctionsChanged = false;
            //comparing old functions to new
            if (!supporterAccessList.Select(a => a.FunctionId).ToList().OrderBy(a => a).SequenceEqual(functionIdList.OrderBy(a => a)))
                isFunctionsChanged = true;

            if (!isUserChanged && !isFunctionsChanged)
            {
                TempData.Put("Notification", _notification.CustomError(_localizer["There is no changes detected"].ToString()));
                return Redirect(Request.Headers["Referer"].ToString());
            }

            if (isUserChanged)
            {
                supporter.ValidTo = DateTime.Now;
                db.Update(supporter);

                var newUserInfo = await _userManager.FindByIdAsync(s.UserId);
                var newSupporter = new SupportTicketingSupporter
                {
                    NickName = string.IsNullOrWhiteSpace(s.NickName) ? newUserInfo.Firstname + " " + newUserInfo.Lastname : s.NickName,
                    UserId = s.UserId
                };

                newSupporter.SupportTicketingSupporterAccesses_SupporterId = new List<SupportTicketingSupporterAccess>();

                var functions = await db.SystemFunction.AsNoTracking().Where(a => functionIdList.Contains(a.Id)).Select(a => new { a.Id, a.SubModuleId }).ToListAsync();
                foreach (var func in functions)
                {
                    supporter.SupportTicketingSupporterAccesses_SupporterId.Add(new SupportTicketingSupporterAccess
                    {
                        FunctionId = func.Id,
                        SubModuleId = func.SubModuleId,
                        SupporterId = supporter.Id
                    });
                }

                db.Add(supporter);

                foreach (var item in supporterAccessList)
                {
                    item.ValidTo = DateTime.Now;
                }

                db.UpdateRange(supporterAccessList.AsEnumerable());
            }
            else
            {
                if (isFunctionsChanged)
                {
                    List<long> functionsToAdd = new();
                    foreach (var item in functionIdList)
                    {
                        if (!supporterAccessList.Any(a => a.FunctionId.Equals(item)))
                        {
                            functionsToAdd.Add(item);
                        }
                    }

                    if (functionsToAdd.Any())
                    {
                        var functions = await db.SystemFunction.AsNoTracking().Where(a => functionsToAdd.Contains(a.Id)).Select(a => new { a.Id, a.SubModuleId }).ToListAsync();
                        foreach (var item in functionsToAdd)
                        {
                            db.Add(new SupportTicketingSupporterAccess
                            {
                                SubModuleId = functions.Where(a => a.Id.Equals(item)).First().SubModuleId,
                                FunctionId = item,
                                SupporterId = supporter.Id
                            });
                        }
                    }

                    foreach (var item in supporterAccessList)
                    {
                        if (!functionIdList.Contains(item.FunctionId))
                        {
                            item.ValidTo = DateTime.Now;
                            db.Update(item);
                        }
                    }
                }
            }
            try
            {
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
                return RedirectToAction(nameof(Supporters));
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }
            return RedirectToAction(nameof(Supporters));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Delete Supporter")]
        [ActionFunction("Ticket Supporters")]
        public async Task<IActionResult> DropSupporter(string rowId)
        {
            var item = await db.SupportTicketingSupporter.Include(a => a.SupportTicketingSupporterAccesses_SupporterId).FirstOrDefaultAsync(a => a.RowId.Equals(rowId));

            if (item == null)
                return NotFound();

            item.ValidTo = DateTime.Now;

            foreach (var a in item.SupportTicketingSupporterAccesses_SupporterId)
            {
                a.ValidTo = item.ValidTo;
            }

            try
            {
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }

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

        public async Task<IActionResult> TypeManagement_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(await db.SupportTicketingType.AsNoTracking().Where(a => !a.ValidTo.HasValue).OrderBy(a => a.Title).ToDataSourceResultAsync(request));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Ticket Type")]
        [ActionFunction("Support Ticketing Types")]
        public async Task<IActionResult> CreateType(SupportTicketingType s)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(Request.Headers["Referer"].ToString());
            }

            db.Add(s);

            try
            {
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Ticket Type")]
        [ActionFunction("Support Ticketing Types")]
        public async Task<IActionResult> EditType(string rowId)
        {
            return PartialView("~/Views/SupportTicketing/Edit/Type.cshtml", await db.SupportTicketingType.AsNoTracking().FirstOrDefaultAsync(a => a.RowId.Equals(rowId)));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Ticket Type")]
        [ActionFunction("Support Ticketing Types")]
        public async Task<IActionResult> EditType(SupportTicketingType s)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var item = await db.SupportTicketingType.FindAsync(s.Id);

            item.DefaultMessage = s.DefaultMessage;
            item.CloseTicketAfterHours = s.CloseTicketAfterHours;
            item.Title = s.Title;
            db.Update(item);

            try
            {
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }
            return RedirectToAction(nameof(TypeManagement));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Delete Ticket Type")]
        [ActionFunction("Support Ticketing Types")]
        public async Task<IActionResult> DropType(string rowid)
        {
            var item = await db.SupportTicketingType.FirstAsync(a => a.RowId.Equals(rowid));
            item.ValidTo = DateTime.Now;

            db.Update(item);

            try
            {
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }
            return RedirectToAction(nameof(TypeManagement));
        }
        #endregion

        private async Task<long> SetTicketSupporter(long FunctionId, long SubModuleId)
        {
            var supporters = await db.SupportTicketingSupporterAccess.AsNoTracking().Where(a => a.FunctionId.Equals(FunctionId) && a.SubModuleId.Equals(SubModuleId)).ToListAsync();
            if (supporters.Count == 0)
                return 0L;

            if (supporters.Count == 1)
                return supporters.Single().SupporterId;

            if (supporters.Count > 1)
            {
                var openTickets = await db.SupportTicketingRoom.AsNoTracking().Where(a => a.Status.Equals((byte)SupportTicketingStatus.Open) &&
                supporters.Select(s => s.SupporterId).Contains(a.SupporterId)).GroupBy(a => a.SupporterId).Select(a => new { SupporterId = a.Key, Count = a.Count() }).ToListAsync();

                return openTickets.OrderBy(a => a.Count).First().SupporterId;
            }
            return 0L;
        }

        private async Task<PartialViewResult> CreateTicketDialog()
        {
            ViewData["Types"] = await db.SupportTicketingType.AsNoTracking().Where(a => !a.ValidTo.HasValue).ToListAsync();
            var subModules = await db.SystemSubModule.AsNoTracking().OrderBy(a => a.Name).ToListAsync();
            ViewData["SubModules"] = subModules;
            ViewData["Functions"] = await db.SystemFunction.AsNoTracking().Where(a => a.SubModuleId.Equals(subModules.First().Id)).OrderBy(a => a.Name).ToListAsync();

            return PartialView("_CreateTicketDialog");
        }
    }
}
