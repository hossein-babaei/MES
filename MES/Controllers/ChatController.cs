using Helpers;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MES.Domain.Models;
using MES.Domain.Models.Message;
using MES.Hubs;
using MES.Infra.Data.Context;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Application.Web.Extensions;
using MES.Application.Interfaces.Message;
using Microsoft.Extensions.Localization;
using MES.Application.ViewModels.Message;
using MES.Domain.Base.Interfaces;
using MES.Application.Library.Models;
using MES.Application.Library.PresentationNotifier;
using MES.Mvc.Helpers;
using MES.Application.Library.StaticContents;
using X.PagedList;
using MES.Application.Interfaces;

namespace MES.Controllers
{

    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class ChatController : BaseController
    {
        private readonly ApplicationDbContext db;
        private readonly ILogger<ChatController> _logger;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;
        private readonly IHubContext<SystemHub> _notificationHub;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMessageService _messageService;
        private readonly IMessageRoomService _messageRoomService;
        private readonly IMessageRoomUserService _messageRoomUserService;
        private readonly IMessageGroupService _messageGroupService;
        private readonly IMessageRecipientService _messageRecipientService;
        private readonly IAdvancedSearchService _advancedSearch;
        public static List<ChatRoomStatusModel> RoomStatuses = new();

        public ChatController(ApplicationDbContext context, ILogger<ChatController> logger, GenerateViewNotification notification, UserManager<ApplicationUser> userManager, IWebHostEnvironment environment, IHubContext<SystemHub> notificationHub, IMessageService messageService, IMessageRoomService messageRoomService, IMessageGroupService messageGroupService, IStringLocalizer<MessageResource> localizer, IMessageRecipientService messageRecipientService, IUnitOfWork unitOfWork, IMessageRoomUserService messageRoomUserService, IAdvancedSearchService advancedSearch)
        {
            db = context;
            _logger = logger;
            _notification = notification;
            _userManager = userManager;
            _environment = environment;
            _notificationHub = notificationHub;
            _messageService = messageService;
            _messageRoomService = messageRoomService;
            _messageGroupService = messageGroupService;
            _messageRecipientService = messageRecipientService;
            _unitOfWork = unitOfWork;
            _localizer = localizer;
            _messageRoomUserService = messageRoomUserService;
            _advancedSearch = advancedSearch;
        }

        #region Chat
        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Get Message Dropdown Content (Ajax)")]
        [ActionFunction("System Online Chat")]
        public async Task<IActionResult> GetMessageDropdownContent()
        {
            string userId = _userManager.GetUserId(User);

            var data = await _messageRoomService.MessageDropdownContent(userId);

            return PartialView("_HeaderMessageDropdown", data);
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Chat")]
        [ActionFunction("System Online Chat")]
        public async Task<IActionResult> Index()
        {
            //var user = await _userManager.FindByNameAsync("test@12345");
            //var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            //await _userManager.ResetPasswordAsync(user, token, "test@12345");

            //await _userManager.CreateAsync(new ApplicationUser
            //{
            //    Firstname = "Test",
            //    Lastname = "2",
            //    PhoneNumber = "09121230456",
            //    PhoneNumberConfirmed = true,
            //    Email = "test@2.com",
            //    EmailConfirmed = true,
            //    UserName = "test@2",
            //    RegisterDate = DateTime.Now
            //}, "test@2");

            string userId = _userManager.GetUserId(User);
            ViewData["UserId"] = userId;

            return View("Chat", await _messageRoomService.GetChatSidebar(userId));
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Search User Or Group From Chat Sidebar (Ajax)")]
        [ActionFunction("System Online Chat")]
        public async Task<JsonResult> ChatSidebarFilter(string text, string type)
        {
            if (type == "User")
            {
                var data = await _userManager.Users.Where(a => (a.Firstname + " " + a.Lastname).Contains(text)).Select(a => new
                {
                    Id = a.Id,
                    Name = a.Firstname + " " + a.Lastname,
                    Type = type
                }).ToListAsync();
                return Json(data);
            }
            else
            {
                var group = await _messageGroupService.FindByTitle(text);

                var data = group.Select(a => new
                {
                    Id = a.RowId,
                    Name = a.Title,
                    Type = type
                }).ToList();

                return Json(data);
            }
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Is User Exist In Chat (Ajax)")]
        [ActionFunction("System Online Chat")]
        public async Task<IActionResult> IsUserInHistory(string id)
        {
            return Json(await _messageRoomService.IsUserInHistory(_userManager.GetUserId(User), id));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Is Group Exist In Chat (Ajax)")]
        [ActionFunction("System Online Chat")]
        public async Task<IActionResult> IsGroupInChat(string id)
        {
            return Json(await _messageGroupService.Any(id));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Chat History (Ajax)")]
        [ActionFunction("System Online Chat")]
        public async Task<IActionResult> ChatHistory(string messageRoomRowId, string itemId, string type, string lastMessageInPageRowId)
        {
            ViewData["MessageRoomId"] = messageRoomRowId;
            var roomGroupId = await _messageRoomService.GetRoomGroupIdByRoomRowId(messageRoomRowId);
            ViewData["IsGroup"] = roomGroupId.HasValue;


            var thisUserId = _userManager.GetUserId(User);
            ViewData["UserId"] = thisUserId;

            ViewData["Type"] = type;
            ViewData["ItemId"] = itemId;

            if (type == "User")
                ViewData["ItemInfo"] = await _userManager.FindByIdAsync(itemId);
            else
                ViewData["ItemInfo"] = await _messageGroupService.Find(itemId);


            var unreads = await _messageService.GetUnreadMessagesIdList(thisUserId, messageRoomRowId);

            long? lastMessageId = 0L;
            if (!string.IsNullOrWhiteSpace(lastMessageInPageRowId))
                lastMessageId = await _messageService.GetMessageIdByRowId(lastMessageInPageRowId);

            if (!lastMessageId.HasValue) return NotFound(_localizer["Room Id not Found."].ToString());

            ViewData["LastMessageId"] = lastMessageId.Value;

            var roomId = await _messageRoomService.GetRoomIdByRoomRowId(messageRoomRowId);
            if (!roomId.HasValue) return NotFound(_localizer["Room Id not Found."].ToString());


            List<ChatConversationsViewModel> data = new();

            if (unreads.Count > 20)
                data = await _messageService.GetChatConversation(roomId.Value, unreads);
            else
                data = await _messageService.GetChatConversation(roomId.Value, lastMessageId.Value);

            //updating isRead
            var unreadMesasges = data.Where(a => unreads.Contains(a.Id)).Select(a => a.Id).ToList();
            var messageRecipients = await _messageRecipientService.GetByMessageIdList(unreadMesasges);
            foreach (var item in messageRecipients)
            {
                item.IsRead = true;
                item.ReadDateTime = DateTime.Now;
                await _messageRecipientService.Update(item);
            }

            try
            {
                await _unitOfWork.CommitAsync();

                await _notificationHub.Clients.Group(thisUserId).SendAsync("DecreaseUnreadMessageQuantity", unreads.Count);
            }
            catch (Exception)
            {
                throw;
            }

            ViewData["RemainingMessages"] = await _messageService.RemainingMessageCount(roomId.Value, lastMessageId.Value) - 20;

            return PartialView("~/Views/Chat/_Chat.cshtml", data);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Find Message In Chat History (Ajax)")]
        [ActionFunction("System Online Chat")]
        public async Task<IActionResult> FindMessageInHistory(string messageRoomRowId, string itemId, string type, string messageRowId, string lastMessageInPageRowId)
        {
            var thisUserId = _userManager.GetUserId(User);
            ViewData["UserId"] = thisUserId;

            ViewData["Type"] = type;
            ViewData["ItemId"] = itemId;

            var groupId = await _messageRoomService.GetRoomGroupIdByRoomRowId(messageRoomRowId);
            ViewData["IsGroup"] = groupId.HasValue;

            var roomId = await _messageRoomService.GetRoomIdByRoomRowId(messageRoomRowId);
            if (!roomId.HasValue) return NotFound(_localizer["Room Id not Found."].ToString());

            var messageId = await _messageService.GetMessageIdByRowId(messageRowId);
            if (!messageId.HasValue) return NotFound(_localizer["Message Id not Found."].ToString());

            var lastMessageId = await _messageService.GetMessageIdByRowId(lastMessageInPageRowId);
            if (!lastMessageId.HasValue) return NotFound(_localizer["Last Message Id not Found."].ToString());

            ViewData["MessageRoomId"] = messageRoomRowId;
            ViewData["LastMessageId"] = lastMessageId;
            if (type == "User")
                ViewData["ItemInfo"] = await _userManager.FindByIdAsync(itemId);
            else
                ViewData["ItemInfo"] = await _messageGroupService.Find(itemId);

            var data = await _messageService.GetChatConversation(roomId.Value, lastMessageId.Value, messageId.Value);

            ViewData["RemainingMessages"] = await _messageService.RemainingMessageCountWithoutValCheck(roomId.Value, messageId.Value);

            return PartialView("~/Views/Chat/_Chat.cshtml", data);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Get User Info For New Room (Ajax)")]
        [ActionFunction("System Online Chat")]
        public async Task<IActionResult> GetUserInfoForNewRoom(string userId)
        {
            return Json(await _userManager.Users.Select(a => new { a.Id, Name = a.Firstname + " " + a.Lastname, a.Avatar }).SingleAsync(a => a.Id.Equals(userId)));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Save Text Only Message (Ajax)")]
        [ActionFunction("System Online Chat")]
        public async Task<IActionResult> SaveMessage(string roomId, string message, string itemId, string type, string replyMessageRowId, List<string> messageReceivers)
        {
            long? replyMessageId = 0L;
            if (!string.IsNullOrEmpty(replyMessageRowId))
                replyMessageId = await _messageService.GetMessageIdByRowId(replyMessageRowId);

            var result = new SaveChatMessageOutputModel();
            try
            {
                result = await _messageService.SaveChatMessage(new SaveMessageViewModel
                {
                    ItemId = itemId,
                    UserId = _userManager.GetUserId(User),
                    Message = message,
                    Receivers = messageReceivers,
                    ReplyMessageId = replyMessageId.Value,
                    RoomId = roomId,
                    RoomStatus = RoomStatuses,
                    Type = type
                });
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }

            if (!result.IsRead)
                await _notificationHub.Clients.Group(itemId).SendAsync("IncreaseUnreadMessageQuantity", 1);

            return Json(new { result.RoomId, result.IsRead, result.MessageRowId });
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Save Message With Attachment (Ajax)")]
        [ActionFunction("System Online Chat")]
        public async Task<IActionResult> SaveMessageAttachment(IFormFile file, string roomId, string itemId, string type, string replyMessageRowId, List<string> messageReceivers)
        {
            //uploading file without size and type limit for now
            var path = Path.Combine(_environment.WebRootPath, "attachments");

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            var fileName = Path.GetRandomFileName() + Path.GetExtension(file.FileName).ToLower();

            using (var stream = new FileStream(Path.Combine(path, fileName), FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            long? replyMessageId = 0L;
            if (!string.IsNullOrEmpty(replyMessageRowId))
                replyMessageId = await _messageService.GetMessageIdByRowId(replyMessageRowId);

            var result = new SaveChatMessageOutputModel();
            try
            {
                result = await _messageService.SaveChatMessage(new SaveMessageViewModel
                {
                    ItemId = itemId,
                    UserId = _userManager.GetUserId(User),
                    Message = file.FileName,
                    FileName = fileName,
                    Receivers = messageReceivers,
                    ReplyMessageId = replyMessageId.Value,
                    RoomId = roomId,
                    RoomStatus = RoomStatuses,
                    Type = type
                });
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }

            if (!result.IsRead)
                await _notificationHub.Clients.Group(itemId).SendAsync("IncreaseUnreadMessageQuantity", 1);

            return Json(new { result.RoomId, result.IsRead, result.MessageRowId, downloadLink = Url.Action("MessageAttachment", "Download", new { id = result.MessageRowId }) });
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Get User Names For Chat (Ajax)")]
        [ActionFunction("System Online Chat")]
        public async Task<IActionResult> GetUsernames(string input)
        {
            var data = JsonConvert.DeserializeObject<List<ChatConversationsMessageReceiversJsonViewModel>>(input);

            List<string> userIdList = data.Select(a => a.UserId).ToList();
            var userData = await _userManager.Users.AsNoTracking().Where(a => userIdList.Contains(a.Id)).Select(a => new { a.Id, a.Firstname, a.Lastname, a.Avatar }).ToListAsync();

            var x = new List<Tuple<string, string, string, bool, DateTime?>>();
            foreach (var item in data)
            {
                var userDataItem = userData.Where(a => a.Id.Equals(item.UserId)).Single();
                x.Add(new(item.UserId, userDataItem.Firstname + " " + userDataItem.Lastname, userDataItem.Avatar, item.IsRead, item.ReadDateTime));
            }

            return Json(x);
        }

        /// <summary>
        /// Adding users to room static member
        /// </summary>
        /// <param name="roomRowId">Room Id</param>
        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Get User Room Status (Ajax)")]
        [ActionFunction("System Online Chat")]
        public async Task<IActionResult> SetUserRoomStatus(string roomRowId)
        {
            string userId = _userManager.GetUserId(User);
            var item = RoomStatuses.SingleOrDefault(a => a.UserId.Equals(userId));
            var roomId = await _messageRoomService.GetRoomIdByRoomRowId(roomRowId);

            if (!roomId.HasValue) return NotFound(_localizer["Room Id not Found."].ToString());

            if (item == null)
            {
                RoomStatuses.Add(new ChatRoomStatusModel
                {
                    RoomId = roomId.Value,
                    UserId = userId
                });
            }
            else
                item.RoomId = roomId.Value;
            return Json(true);
        }
        #endregion

        #region UserGroupManagement
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "User Group Chat List")]
        [ActionFunction("User Online Chat Group Management")]
        public async Task<IActionResult> UserGroups(int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _messageGroupService.GetManagementData(pageNum, pageSize, _userManager.GetUserId(User));
            return View();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "User Group Chat Search")]
        [ActionFunction("User Online Chat Group Management")]
        public async Task<IActionResult> UserGroups_Search(PagedListRequestModel request)
        {
            request = _advancedSearch.ProccessRequest(request, "Id", "desc");
            var data = await _messageGroupService.GetManagementData(request, _advancedSearch.MakeQuery(request.Input, "MessageGroup"), _userManager.GetUserId(User));

            ViewData["Data"] = data;

            return PartialView();
        }

        [HttpGet]
        [Display(Name = "Create New Chat Group")]
        [ActionFunction("User Online Chat Group Management")]
        public IActionResult CreateGroup()
        {
            return View("~/Views/Chat/Create/Group.cshtml");
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Filter Users From Create Chat Group Form (Ajax)")]
        [ActionFunction("User Online Chat Group Management")]
        public async Task<JsonResult> FilterUsers(string text, string selected)
        {
            string userId = _userManager.GetUserId(User);

            List<string> selectedUsers = new();
            selectedUsers.Add(userId);

            if (selected != null)
                selectedUsers.AddRange(selected.Split(',').ToList());

            return Json(await _userManager.Users.Where(a => !selectedUsers.Contains(a.Id) && (a.Firstname + " " + a.Lastname).Contains(text)).Select(a => new
            {
                Id = a.Id,
                Name = a.Firstname + " " + a.Lastname
            }).ToListAsync());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create New Chat Group")]
        [ActionFunction("User Online Chat Group Management")]
        public async Task<IActionResult> CreateGroup(CreateGroupChatVM m)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return View("~/Views/Chat/Create/Group.cshtml", m);
            }

            string userId = _userManager.GetUserId(User);

            var commandModel = new CreateRoomWithDependencyViewModel
            {
                CommaSepratedSlectedUsers = m.SelectedUsers,
                Title = m.Title,
                UserId = userId,
                GroupType = MessageGroupTypes.Private
            };

            if (m.Avatar != null)
            {
                //uploading file without size and type limit for now
                var path = Path.Combine(_environment.WebRootPath, "img", "chat-groups");

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                var fileName = Path.GetRandomFileName() + Path.GetExtension(m.Avatar.FileName).ToLower();

                using var stream = new FileStream(Path.Combine(path, fileName), FileMode.Create);
                await m.Avatar.CopyToAsync(stream);
                commandModel.GroupAvatar = fileName;
            }

            var result = new List<PresentationNotifierModel>();
            try
            {
                result = TranslateMessage(await _messageRoomService.CreateRoomWithDependency(commandModel));

                result.Add(SuccessMessage());
                TempData.Put("NotificationList", result);

                return RedirectToAction(nameof(UserGroups));
            }
            catch (Exception ex)
            {
                result.Add(ExceptionMessage(ex.Message));
            }

            TempData.Put("NotificationList", result);
            return View("~/Views/Chat/Create/Group.cshtml");
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Chat Group")]
        [ActionFunction("User Online Chat Group Management")]
        public async Task<IActionResult> EditGroup(string id)
        {
            var group = await _messageGroupService.GetEditMessageGroup(id);

            group.RoomUsers.Remove(group.RoomUsers.Single(a => a.UserId.Equals(group.OwnerUserId)));

            ViewData["GroupInfo"] = group;
            return View("~/Views/Chat/Edit/Group.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Delete Member From Chat Group")]
        [ActionFunction("User Online Chat Group Management")]
        public async Task<IActionResult> RemoveGroupMember(string id)
        {
            var result = TranslateMessage(await _messageRoomUserService.UpdateMessageRoomUserByValidTo(id));
            try
            {
                if (!result.Any(a => a.Type == ViewNotificationTypes.error))
                {
                    await _unitOfWork.CommitAsync();
                    result.Add(SuccessMessage());
                }
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }

            TempData.Put("NotificationList", result);
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Chat Group Member")]
        [ActionFunction("User Online Chat Group Management")]
        public async Task<IActionResult> CreateGroupMember(string groupRowId, string userId)
        {
            var messageGroup = await _messageGroupService.Find(groupRowId);

            var rowId = Guid.NewGuid().ToString();
            var result = TranslateMessage(await _messageRoomUserService.CreateMessageRoomUserWithRowId(new CreateMessageGroupRequestViewModel
            {
                MessageGroupId = messageGroup.Id,
                UserId = userId,
                RowId = rowId
            }));

            try
            {
                await _unitOfWork.CommitAsync();
                return Json(new { rowId = rowId });
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
            }

            TempData.Put("NotificationList", result);
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Chat Group")]
        [ActionFunction("User Online Chat Group Management")]
        public async Task<IActionResult> EditGroup(EditGroupChatVM m)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(Request.Headers["Referer"].ToString());
            }
            var result = TranslateMessage(await _messageGroupService.EditMessageGroupCustom(new EditMessageGroupCustomViewModel
            {
                Avatar = m.Avatar,
                RowId = m.RowId,
                Title = m.Title,
                UploadPath = Path.Combine(_environment.WebRootPath, "img", "chat-groups")
            }));

            try
            {
                if (!result.Any(a => a.Type == ViewNotificationTypes.error))
                {
                    await _unitOfWork.CommitAsync();
                    result.Add(SuccessMessage());
                }

                TempData.Put("NotificationList", result);
                return RedirectToAction(nameof(UserGroups));
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
                TempData.Put("NotificationList", result);
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Delete Chat Group")]
        [ActionFunction("User Online Chat Group Management")]
        public async Task<IActionResult> RemoveGroup(string id)
        {
            var group = await _messageGroupService.Find(id);
            if (group == null) return Redirect(Request.Headers["Referer"].ToString());

            group.ValidTo = DateTime.Now;
            var result = TranslateMessage(await _messageGroupService.Update(group));
            try
            {
                await _unitOfWork.CommitAsync();
                result.Add(SuccessMessage());
                TempData.Put("NotificationList", result);
                return RedirectToAction(nameof(UserGroups));
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
                TempData.Put("NotificationList", result);
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

        #region AdminGroupManagement

        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Chat Group Manager")]
        [ActionFunction("System Online Chat Group Management")]
        public async Task<IActionResult> GroupManager(int? p, int? size)
        {
            int pageNum = p ?? 1;
            int pageSize = size ?? PagedListDefaults.GetPageSize();

            ViewData["Data"] = await _messageGroupService.GetPublicGroupManagementData(pageNum, pageSize);
            return View();
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Chat Group Manager Search")]
        [ActionFunction("System Online Chat Group Management")]
        public async Task<IActionResult> GroupManager_Search(PagedListRequestModel request)
        {
            request = _advancedSearch.ProccessRequest(request, "Id", "desc");
            var data = await _messageGroupService.GetPublicGroupManagementData(request, _advancedSearch.MakeQuery(request.Input, "MessageGroupManagementView"));

            ViewData["Data"] = data;
            return PartialView();
        }

        [HttpGet]
        [Display(Name = "Create Public Group Page")]
        public IActionResult CreatePublicGroup()
        {
            return View("~/Views/Chat/Create/PublicGroup.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Public Chat Group")]
        [ActionFunction("System Online Chat Group Management")]
        public async Task<IActionResult> CreatePublicGroup(CreateGroupChatVM m)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return View("~/Views/Chat/Create/PublicGroup.cshtml", m);
            }

            string userId = _userManager.GetUserId(User);
            
            var commandModel = new CreateRoomWithDependencyViewModel
            {
                CommaSepratedSlectedUsers = m.SelectedUsers,
                Title = m.Title,
                UserId = userId,
                GroupType = MessageGroupTypes.Public
            };

            if (m.Avatar != null)
            {
                //uploading file without size and type limit for now
                var path = Path.Combine(_environment.WebRootPath, "img", "chat-groups");

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                var fileName = Path.GetRandomFileName() + Path.GetExtension(m.Avatar.FileName).ToLower();

                using var stream = new FileStream(Path.Combine(path, fileName), FileMode.Create);
                await m.Avatar.CopyToAsync(stream);

                commandModel.GroupAvatar = fileName;
            }

            var result = new List<PresentationNotifierModel>();
            try
            {
                result = TranslateMessage(await _messageRoomService.CreateRoomWithDependency(commandModel));

                result.Add(SuccessMessage());
                TempData.Put("NotificationList", result);

                return RedirectToAction(nameof(GroupManager));
            }
            catch (Exception ex)
            {
                result.Add(ExceptionMessage(ex.Message));
            }

            return View("~/Views/Chat/Create/PublicGroup.cshtml");
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Public Chat Group Page")]
        [ActionFunction("System Online Chat Group Management")]
        public async Task<IActionResult> EditPublicGroup(string id)
        {
            var group = await _messageGroupService.GetEditMessageGroup(id);

            group.RoomUsers.Remove(group.RoomUsers.Single(a => a.UserId.Equals(group.OwnerUserId)));

            ViewData["GroupInfo"] = group;
            return View("~/Views/Chat/Edit/Group.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.PostUpdate)]
        [Display(Name = "Save Edit Public Chat Group")]
        [ActionFunction("System Online Chat Group Management")]
        public async Task<IActionResult> EditPublicGroup(EditGroupChatVM m)
        {
            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(Request.Headers["Referer"].ToString());
            }

            if (!ModelState.IsValid)
            {
                TempData.Put("Notification", _notification.GlobalFormInvalid());
                return Redirect(Request.Headers["Referer"].ToString());
            }
            var result = TranslateMessage(await _messageGroupService.EditMessageGroupCustom(new EditMessageGroupCustomViewModel
            {
                Avatar = m.Avatar,
                RowId = m.RowId,
                Title = m.Title,
                UploadPath = Path.Combine(_environment.WebRootPath, "img", "chat-groups")
            }));

            try
            {
                if (!result.Any(a => a.Type == ViewNotificationTypes.error))
                {
                    await _unitOfWork.CommitAsync();
                    result.Add(SuccessMessage());
                }

                TempData.Put("NotificationList", result);
                return RedirectToAction(nameof(GroupManager));
            }
            catch (Exception e)
            {
                result.Add(ExceptionMessage(e.Message));
                TempData.Put("NotificationList", result);
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion
    }
}
