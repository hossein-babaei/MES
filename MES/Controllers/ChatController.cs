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

namespace MES.Controllers
{

    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class ChatController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly ILogger<ChatController> _logger;
        private readonly GenerateViewNotification _notification;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWebHostEnvironment _environment;
        private readonly IHubContext<SystemHub> _notificationHub;
        public static List<RoomStatusVM> RoomStatuses = new();

        public ChatController(ApplicationDbContext context, ILogger<ChatController> logger, GenerateViewNotification notification, UserManager<ApplicationUser> userManager, IWebHostEnvironment environment, IHubContext<SystemHub> notificationHub)
        {
            db = context;
            _logger = logger;
            _notification = notification;
            _userManager = userManager;
            _environment = environment;
            _notificationHub = notificationHub;
        }

        #region Chat
        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Get Message Dropdown Content (Ajax)")]
        [ActionFunction("System Online Chat")]
        public async Task<IActionResult> GetMessageDropdownContent()
        {
            string userId = _userManager.GetUserId(User);

            var data = await (from a in db.MessageRoom
                              join b in db.MessageRoomUser on a.Id equals b.MessageRoomId
                              where !b.UserId.Equals(userId) && (from m in db.MessageRoomUser
                                                                 where m.UserId == userId && m.MessageRoomId == a.Id
                                                                 select m).Any()
                              join c in db.ApplicationUser on b.UserId equals c.Id
                              join d in db.MessageUsersStatuses on b.UserId equals d.UserId into dd
                              from e in dd.DefaultIfEmpty()
                              let f = (from message in db.Message
                                       join messageRecipient in db.MessageRecipient on message.Id equals messageRecipient.MessageId
                                       where message.MessageRoomId.Equals(a.Id) && !messageRecipient.IsRead && messageRecipient.UserId.Equals(userId)
                                       select message).OrderByDescending(a => a.CreatedAt).FirstOrDefault()
                              where f != null

                              select new HeaderMessageDropdownVM
                              {
                                  IsOnline = e == null ? false : e.IsOnline,
                                  RoomId = a.Id,
                                  ChatPartnerName = c.Firstname + " " + c.Lastname,
                                  ChatPartnerId = c.Id,
                                  UpdatedAt = a.UpdatedAt,
                                  UnreadMessageCount = ((from h in db.Message
                                                         join i in db.MessageRecipient on new { messageId = h.Id, roomId = h.MessageRoomId } equals new { messageId = i.MessageId, roomId = a.Id }
                                                         where i.UserId == userId && i.IsRead == false
                                                         select i.Id).Count()),
                                  MessageContent = f.MessageContent,
                                  MessageFile = f.MessageFile,
                                  MessageRowId = f.RowId
                              }).OrderByDescending(a => a.UpdatedAt).ToListAsync();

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

            var thisUserRooms = await (from b in db.MessageRoom
                                       join c in db.MessageRoomUser on b.Id equals c.MessageRoomId
                                       where !c.UserId.Equals(userId) && (from m in db.MessageRoomUser
                                                                          where m.UserId == userId && m.MessageRoomId == b.Id
                                                                          select m).Any() && !b.GroupId.HasValue
                                       join d in db.ApplicationUser on c.UserId equals d.Id
                                       join e in db.MessageUsersStatuses on c.UserId equals e.UserId into ee
                                       from f in ee.DefaultIfEmpty()
                                       select new ChatSidebarVM
                                       {
                                           IsOnline = f == null ? false : f.IsOnline,
                                           IsGroup = b.GroupId.HasValue,
                                           RoomRowId = b.RowId,
                                           SidebarItemName = d.Firstname + " " + d.Lastname,
                                           SidebarItemId = d.Id,
                                           Avatar = d.Avatar,
                                           Type = "User",
                                           UpdatedAt = b.UpdatedAt,
                                           RoomRecipient = JsonConvert.SerializeObject(from r in db.MessageRoomUser where r.MessageRoomId.Equals(b.Id) && !r.UserId.Equals(userId) select r.UserId).ToString(),
                                           UnreadMessageCount = ((from h in db.Message
                                                                  join i in db.MessageRecipient on new { messageId = h.Id, roomId = h.MessageRoomId } equals new { messageId = i.MessageId, roomId = b.Id }
                                                                  where i.UserId == userId && i.IsRead == false
                                                                  select i.Id).Count())
                                       }).ToListAsync();


            var thisUserGroups = await (from b in db.MessageRoom
                                        join c in db.MessageRoomUser on b.Id equals c.MessageRoomId
                                        where c.UserId.Equals(userId) && b.GroupId.HasValue
                                        join g in db.MessageGroup on b.GroupId equals g.Id
                                        select new ChatSidebarVM
                                        {
                                            IsOnline = true,
                                            IsGroup = b.GroupId.HasValue,
                                            RoomRowId = b.RowId,
                                            SidebarItemName = g.Title,
                                            SidebarItemId = g.RowId,
                                            Avatar = g.Avatar,
                                            Type = "Group",
                                            UpdatedAt = b.UpdatedAt,
                                            RoomRecipient = JsonConvert.SerializeObject(from r in db.MessageRoomUser where r.MessageRoomId.Equals(b.Id) && !r.UserId.Equals(userId) select r.UserId).ToString(),
                                            UnreadMessageCount = ((from h in db.Message
                                                                   join i in db.MessageRecipient on new { messageId = h.Id, roomId = h.MessageRoomId } equals new { messageId = i.MessageId, roomId = b.Id }
                                                                   where i.UserId == userId && i.IsRead == false
                                                                   select i.Id).Count())
                                        }).ToListAsync();

            thisUserRooms.AddRange(thisUserGroups);

            return View("Chat", thisUserRooms.OrderByDescending(a => a.UpdatedAt));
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
                var data = await db.MessageGroup.Where(a => a.Title.Contains(text)).Select(a => new
                {
                    Id = a.RowId,
                    Name = a.Title,
                    Type = type
                }).ToListAsync();
                return Json(data);
            }
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Is User Exist In Chat (Ajax)")]
        [ActionFunction("System Online Chat")]
        public async Task<IActionResult> IsUserInHistory(string id)
        {
            var count = await (from a in db.MessageRoomUser
                               where a.UserId.Equals(_userManager.GetUserId(User))
                               join b in db.MessageRoom on a.MessageRoomId equals b.Id
                               join c in db.MessageRoomUser on b.Id equals c.MessageRoomId
                               where c.UserId.Equals(id)
                               join d in db.ApplicationUser on c.UserId equals d.Id
                               select d).CountAsync();
            if (count > 0)
                return Json(true);
            else
                return Json(false);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Is Group Exist In Chat (Ajax)")]
        [ActionFunction("System Online Chat")]
        public async Task<IActionResult> IsGroupInChat(string id)
        {
            return Json(await db.MessageGroup.AnyAsync(a => a.RowId.Equals(id)));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Chat History (Ajax)")]
        [ActionFunction("System Online Chat")]
        public async Task<IActionResult> ChatHistory(string messageRoomRowId, string itemId, string type, string lastMessageInPageRowId)
        {
            ViewData["MessageRoomId"] = messageRoomRowId;
            var roomGroupId = await db.MessageRoom.AsNoTracking().Where(a => a.RowId.Equals(messageRoomRowId)).Select(a => a.GroupId).FirstAsync();
            ViewData["IsGroup"] = roomGroupId.HasValue; 


            var thisUserId = _userManager.GetUserId(User);
            ViewData["UserId"] = thisUserId;

            ViewData["Type"] = type;
            ViewData["ItemId"] = itemId;

            if (type == "User")
                ViewData["ItemInfo"] = await _userManager.FindByIdAsync(itemId);
            else
                ViewData["ItemInfo"] = await db.MessageGroup.AsNoTracking().FirstAsync(a => a.RowId.Equals(itemId));


            var unreads = await (from a in db.MessageRecipient
                                 join b in db.Message on a.MessageId equals b.Id
                                 join c in db.MessageRoom on b.MessageRoomId equals c.Id
                                 where !a.IsRead && a.UserId.Equals(thisUserId) && c.RowId.Equals(messageRoomRowId)
                                 select b.Id).OrderBy(a => a).ToListAsync();

            var lastMessageId = 0L;
            if (!string.IsNullOrWhiteSpace(lastMessageInPageRowId))
                lastMessageId = await db.Message.AsNoTracking().Where(a => a.RowId.Equals(lastMessageInPageRowId)).Select(a => a.Id).FirstAsync();

            ViewData["LastMessageId"] = lastMessageId;

            var roomId = await db.MessageRoom.AsNoTracking().Where(a => a.RowId.Equals(messageRoomRowId)).Select(a => a.Id).FirstAsync();


            List<Message> data = new();

            if (unreads.Count > 20)
            {
                data = await db.Message.Include(a => a.ApplicationUser).Include(a => a.MessageRecipients_MessageId).Include(a => a.ReplyMessage).Where(a => a.MessageRoomId.Equals(roomId) && a.Id >= unreads.First()).OrderByDescending(a => a.CreatedAt).ToListAsync();
                data.AddRange(await db.Message.Include(a => a.ApplicationUser).Include(a => a.MessageRecipients_MessageId).Include(a => a.ReplyMessage).Where(a => a.MessageRoomId.Equals(roomId) && a.Id < unreads.First()).OrderByDescending(a => a.CreatedAt).Take(20).ToListAsync());
                data = data.OrderByDescending(a => a.CreatedAt).ToList();
            }
            else
                data = await db.Message.Include(a => a.ApplicationUser).Include(a => a.MessageRecipients_MessageId).Include(a => a.ReplyMessage)
                            .Where(a => a.MessageRoomId.Equals(roomId) && lastMessageId.Equals(0L) ? true : a.Id < lastMessageId)
                            .OrderByDescending(a => a.CreatedAt).Take(20).ToListAsync();

            List<Message> unTouchedData = new();
            foreach (var item in data.ToArray())
            {
                var m = new Message
                {
                    ApplicationUser = item.ApplicationUser,
                    CreatedAt = item.CreatedAt,
                    Id = item.Id,
                    MessageContent = item.MessageContent,
                    MessageRoom = item.MessageRoom,
                    MessageRoomId = item.MessageRoomId,
                    RowId = item.RowId,
                    SenderId = item.SenderId,
                    MessageFile = item.MessageFile,
                    MessageRecipients_MessageId = new List<MessageRecipient>(),
                    ReplyMessage = new Message(),
                    ReplyMessageId = item.ReplyMessageId
                };

                m.ReplyMessage = item.ReplyMessage;

                foreach (var i in item.MessageRecipients_MessageId)
                {
                    var mr = new MessageRecipient
                    {
                        Id = i.Id,
                        ApplicationUser = i.ApplicationUser,
                        IsRead = i.IsRead,
                        MessageId = i.MessageId,
                        ReadDateTime = i.ReadDateTime,
                        RowId = i.RowId,
                        UserId = i.UserId,
                        Message = m
                    };
                    m.MessageRecipients_MessageId.Add(mr);
                }

                unTouchedData.Add(m);
            }

            //updating isRead
            var unreadMesasges = data.Where(a => unreads.Contains(a.Id));
            foreach (var item in unreadMesasges.AsParallel())
            {
                    var receiver = item.MessageRecipients_MessageId.Where(a => a.UserId.Equals(thisUserId)).Single();
                    receiver.IsRead = true;
                    receiver.ReadDateTime = DateTime.Now;
                    db.Update(item);
            }

            try
            {
                await db.SaveChangesAsync();

                await _notificationHub.Clients.Group(thisUserId).SendAsync("DecreaseUnreadMessageQuantity", unreads.Count);
            }
            catch (Exception)
            {
                throw;
            }

            ViewData["RemainingMessages"] = await db.Message.AsNoTracking().CountAsync(a => a.MessageRoomId.Equals(roomId) && lastMessageId.Equals(0L) ? true : a.Id < lastMessageId) - 20;

            return PartialView("~/Views/Chat/_Chat.cshtml", unTouchedData);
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

            var room = await db.MessageRoom.AsNoTracking().Where(a => a.RowId.Equals(messageRoomRowId)).Select(a => new { a.Id, a.GroupId }).FirstAsync();
            ViewData["IsGroup"] = room.GroupId.HasValue;

            var roomId = room.Id;
            var messageId = await db.Message.AsNoTracking().Where(a => a.RowId.Equals(messageRowId)).Select(a => a.Id).FirstAsync();
            var lastMessageId = await db.Message.AsNoTracking().Where(a => a.RowId.Equals(lastMessageInPageRowId)).Select(a => a.Id).FirstAsync();

            ViewData["MessageRoomId"] = messageRoomRowId;
            ViewData["LastMessageId"] = lastMessageId;
            if (type == "User")
                ViewData["ItemInfo"] = await _userManager.FindByIdAsync(itemId);
            else
                ViewData["ItemInfo"] = await db.MessageGroup.AsNoTracking().FirstAsync(a => a.RowId.Equals(itemId));

            List<Message> data = new();

            data = await db.Message.Include(a => a.ApplicationUser).Include(a => a.MessageRecipients_MessageId).Include(a => a.ReplyMessage)
                    .Where(a => a.MessageRoomId.Equals(roomId) && a.Id < lastMessageId && a.Id >= messageId)
                    .OrderByDescending(a => a.CreatedAt).ToListAsync();

            ViewData["RemainingMessages"] = await db.Message.AsNoTracking().CountAsync(a => a.MessageRoomId.Equals(roomId) && a.Id < messageId);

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
            string messageRowId;

            bool isRead = false;
            var userId = _userManager.GetUserId(User);

            long replyMessageId = 0L;
            if (!string.IsNullOrEmpty(replyMessageRowId))
                replyMessageId = await db.Message.AsNoTracking().Where(a => a.RowId.Equals(replyMessageRowId)).Select(a => a.Id).FirstOrDefaultAsync();

            if (type == "User")
            {
                if (string.IsNullOrEmpty(roomId))
                {
                    var room = new MessageRoom
                    {
                        StartedByUserId = userId
                    };

                    room.MessageRoomUsers_MessageRoomId = new List<MessageRoomUser>
                {
                new MessageRoomUser
                {
                    MessageRoomId = room.Id,
                    UserId = userId
                },
                new MessageRoomUser
                {
                    MessageRoomId = room.Id,
                    UserId = itemId
                }
                };

                    var msg = new Message
                    {
                        MessageContent = message,
                        MessageRoomId = room.Id,
                        SenderId = userId
                    };
                    messageRowId = msg.RowId;

                    if (replyMessageId != 0L)
                        msg.ReplyMessageId = replyMessageId;

                    room.Messages_MessageRoomId = new List<Message> { msg };

                    msg.MessageRecipients_MessageId = new List<MessageRecipient>
                {
                    new MessageRecipient
                {
                    IsRead = false,
                    MessageId = msg.Id,
                    UserId = itemId
                }
                };

                    db.Add(room);
                    try
                    {
                        await db.SaveChangesAsync();

                        roomId = room.RowId;
                    }
                    catch (Exception e)
                    {
                        return StatusCode(500, e.Message);
                    }
                }
                else
                {
                    var room = await db.MessageRoom.FirstOrDefaultAsync(a => a.RowId.Equals(roomId));
                    room.UpdatedAt = DateTime.Now;
                    db.Update(room);


                    var msg = new Message
                    {
                        MessageContent = message,
                        MessageRoomId = room.Id,
                        SenderId = userId
                    };
                    messageRowId = msg.RowId;

                    if (replyMessageId != 0L)
                        msg.ReplyMessageId = replyMessageId;

                    if (RoomStatuses.Any(a => a.UserId.Equals(itemId) && a.RoomId.Equals(room.Id)))
                    {

                        msg.MessageRecipients_MessageId = new List<MessageRecipient>
                {
                    new MessageRecipient
                {
                        ReadDateTime = DateTime.Now,
                    IsRead = true,
                    MessageId = msg.Id,
                    UserId = itemId
                }
                };

                        isRead = true;

                    }
                    else
                    {

                        msg.MessageRecipients_MessageId = new List<MessageRecipient>
                {
                    new MessageRecipient
                {
                    IsRead = false,
                    MessageId = msg.Id,
                    UserId = itemId
                }
                };

                    }

                    db.Add(msg);

                    try
                    {
                        await db.SaveChangesAsync();
                        roomId = room.RowId;
                    }
                    catch (Exception e)
                    {
                        return StatusCode(500, e.Message);
                    }
                }
            }
            else
            {
                var room = await db.MessageRoom.FirstOrDefaultAsync(a => a.RowId.Equals(roomId));
                room.UpdatedAt = DateTime.Now;
                db.Update(room);


                var msg = new Message
                {
                    MessageContent = message,
                    MessageRoomId = room.Id,
                    SenderId = userId
                };
                messageRowId = msg.RowId;

                if (replyMessageId != 0L)
                    msg.ReplyMessageId = replyMessageId;


                int readCount = 0;
                msg.MessageRecipients_MessageId = new List<MessageRecipient>();

                foreach (var user in messageReceivers)
                {
                    if (RoomStatuses.Any(a => a.UserId.Equals(user) && a.RoomId.Equals(room.Id)))
                    {

                        msg.MessageRecipients_MessageId.Add(new MessageRecipient
                        {
                            ReadDateTime = DateTime.Now,
                            IsRead = true,
                            MessageId = msg.Id,
                            UserId = user
                        });

                        readCount++;

                    }
                    else
                    {

                        msg.MessageRecipients_MessageId.Add(new MessageRecipient
                        {
                            IsRead = false,
                            MessageId = msg.Id,
                            UserId = user
                        });

                    }
                }

                if (readCount == messageReceivers.Count)
                    isRead = true;

                db.Add(msg);

                try
                {
                    await db.SaveChangesAsync();
                    roomId = room.RowId;
                }
                catch (Exception e)
                {
                    return StatusCode(500, e.Message);
                }
            }

            if (!isRead)
                await _notificationHub.Clients.Group(itemId).SendAsync("IncreaseUnreadMessageQuantity", 1);

            return Json(new { roomId, isRead, messageRowId });
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Save Message With Attachment (Ajax)")]
        [ActionFunction("System Online Chat")]
        public async Task<IActionResult> SaveMessageAttachment(IFormFile file, string roomId, string itemId, string type, string replyMessageRowId, List<string> messageReceivers)
        {
            string messageRowId;
            bool isRead = false;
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

            long replyMessageId = 0L;
            if (!string.IsNullOrEmpty(replyMessageRowId))
                replyMessageId = await db.Message.AsNoTracking().Where(a => a.RowId.Equals(replyMessageRowId)).Select(a => a.Id).FirstOrDefaultAsync();

            if (type=="User")
            {
                if (string.IsNullOrEmpty(roomId))
                {
                    var room = new MessageRoom
                    {
                        StartedByUserId = userId
                    };

                    room.MessageRoomUsers_MessageRoomId = new List<MessageRoomUser>
                {
                new MessageRoomUser
                {
                    MessageRoomId = room.Id,
                    UserId = userId
                },
                new MessageRoomUser
                {
                    MessageRoomId = room.Id,
                    UserId = itemId
                }
                };

                    var msg = new Message
                    {
                        MessageContent = file.FileName,
                        MessageFile = fileName,
                        MessageRoomId = room.Id,
                        SenderId = userId
                    };

                    if (replyMessageId != 0L)
                        msg.ReplyMessageId = replyMessageId;

                    room.Messages_MessageRoomId = new List<Message> { msg };

                    msg.MessageRecipients_MessageId = new List<MessageRecipient>
                {
                    new MessageRecipient
                {
                    IsRead = false,
                    MessageId = msg.Id,
                    UserId = itemId
                }
                };

                    db.Add(room);
                    try
                    {
                        await db.SaveChangesAsync();

                        roomId = room.RowId;
                        messageRowId = msg.RowId;
                    }
                    catch (Exception e)
                    {
                        return StatusCode(500, e.Message);
                    }
                }
                else
                {
                    var room = await db.MessageRoom.FirstOrDefaultAsync(a => a.RowId.Equals(roomId));
                    room.UpdatedAt = DateTime.Now;
                    db.Update(room);


                    var msg = new Message
                    {
                        MessageContent = file.FileName,
                        MessageFile = fileName,
                        MessageRoomId = room.Id,
                        SenderId = userId
                    };

                    if (replyMessageId != 0L)
                        msg.ReplyMessageId = replyMessageId;

                    if (RoomStatuses.Any(a => a.UserId.Equals(itemId) && a.RoomId.Equals(room.Id)))
                    {

                        msg.MessageRecipients_MessageId = new List<MessageRecipient>
                {
                    new MessageRecipient
                {
                        ReadDateTime = DateTime.Now,
                    IsRead = true,
                    MessageId = msg.Id,
                    UserId = itemId
                }
                };

                        isRead = true;

                    }
                    else
                    {

                        msg.MessageRecipients_MessageId = new List<MessageRecipient>
                {
                    new MessageRecipient
                {
                    IsRead = false,
                    MessageId = msg.Id,
                    UserId = itemId
                }
                };

                    }

                    db.Add(msg);

                    try
                    {
                        await db.SaveChangesAsync();

                        roomId = room.RowId;
                        messageRowId = msg.RowId;
                    }
                    catch (Exception e)
                    {
                        return StatusCode(500, e.Message);
                    }
                }
            }
            else
            {
                var room = await db.MessageRoom.FirstOrDefaultAsync(a => a.RowId.Equals(roomId));
                room.UpdatedAt = DateTime.Now;
                db.Update(room);


                var msg = new Message
                {
                    MessageContent = file.FileName,
                    MessageFile = fileName,
                    MessageRoomId = room.Id,
                    SenderId = userId
                };

                if (replyMessageId != 0L)
                    msg.ReplyMessageId = replyMessageId;

                int readCount = 0;
                msg.MessageRecipients_MessageId = new List<MessageRecipient>();

                foreach (var user in messageReceivers)
                {
                    if (RoomStatuses.Any(a => a.UserId.Equals(user) && a.RoomId.Equals(room.Id)))
                    {

                        msg.MessageRecipients_MessageId.Add(new MessageRecipient
                        {
                            ReadDateTime = DateTime.Now,
                            IsRead = true,
                            MessageId = msg.Id,
                            UserId = user
                        });

                        readCount++;

                    }
                    else
                    {

                        msg.MessageRecipients_MessageId.Add(new MessageRecipient
                        {
                            IsRead = false,
                            MessageId = msg.Id,
                            UserId = user
                        });

                    }
                }

                if (readCount == messageReceivers.Count)
                    isRead = true;

                db.Add(msg);

                try
                {
                    await db.SaveChangesAsync();

                    roomId = room.RowId;
                    messageRowId = msg.RowId;
                }
                catch (Exception e)
                {
                    return StatusCode(500, e.Message);
                }
            }


            if (!isRead)
                await _notificationHub.Clients.Group(itemId).SendAsync("IncreaseUnreadMessageQuantity", 1);

            return Json(new { roomId, isRead, messageRowId, downloadLink = Url.Action("MessageAttachment", "Download", new { id = messageRowId }) });
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Get User Names For Chat (Ajax)")]
        [ActionFunction("System Online Chat")]
        public async Task<IActionResult> GetUsernames(string input)
        {
            var data = JsonConvert.DeserializeObject<List<MessageReceiversJsonVM>>(input);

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
        public JsonResult SetUserRoomStatus(string roomRowId)
        {
            string userId = _userManager.GetUserId(User);
            var item = RoomStatuses.SingleOrDefault(a => a.UserId.Equals(userId));
            var roomId = db.MessageRoom.AsNoTracking().Where(a => a.RowId.Equals(roomRowId)).Select(a => a.Id).Single();

            if (item == null)
            {
                RoomStatuses.Add(new RoomStatusVM
                {
                    RoomId = roomId,
                    UserId = userId
                });
            }
            else
                item.RoomId = roomId;
            return Json(true);
        }
        #endregion

        #region UserGroupManagement
        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "User Group Chat List")]
        [ActionFunction("User Online Chat Group Management")]
        public IActionResult UserGroups()
        {
            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "User Group Chat Kendo Grid")]
        [ActionFunction("User Online Chat Group Management")]
        public async Task<IActionResult> UserGroups_Read([DataSourceRequest] DataSourceRequest request)
        {
            string userId = _userManager.GetUserId(User);
            return Json(await db.MessageGroup.AsNoTracking().Where(a => a.OwnerUserId.Equals(userId)).OrderBy(a => a.Title).ToDataSourceResultAsync(request));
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

            List<string> selectedUsers = new();
            if (!string.IsNullOrWhiteSpace(m.SelectedUsers))
                selectedUsers = m.SelectedUsers.Split(',').ToList();

            selectedUsers.Add(userId);

            var room = new MessageRoom
            {
                StartedByUserId = userId
            };

            room.MessageGroup = new MessageGroup
            {
                MessageRoomId = room.Id,
                Type = MessageGroupTypes.Private,
                OwnerUserId = userId,
                Title = m.Title
            };

            room.MessageRoomUsers_MessageRoomId = new List<MessageRoomUser>();

            foreach (var user in selectedUsers)
            {
                room.MessageRoomUsers_MessageRoomId.Add(new MessageRoomUser
                {
                    MessageRoomId = room.Id,
                    UserId = user
                });
            }

            if (m.Avatar != null)
            {
                //uploading file without size and type limit for now
                var path = Path.Combine(_environment.WebRootPath, "img", "chat-groups");

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                var fileName = Path.GetRandomFileName() + Path.GetExtension(m.Avatar.FileName).ToLower();

                using var stream = new FileStream(Path.Combine(path, fileName), FileMode.Create);
                await m.Avatar.CopyToAsync(stream);

                room.MessageGroup.Avatar = fileName;
            }

            db.Add(room);

            try
            {
                await db.SaveChangesAsync();

                room.GroupId = room.MessageGroup.Id;

                await db.SaveChangesAsync();

                TempData.Put("Notification", _notification.GlobalSuccess());
                return RedirectToAction(nameof(UserGroups));
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }
            return View("~/Views/Chat/Create/Group.cshtml");
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Chat Group")]
        [ActionFunction("User Online Chat Group Management")]
        public async Task<IActionResult> EditGroup(string id)
        {
            var group = await db.MessageGroup.Include(a => a.MessageRoom).ThenInclude(a => a.MessageRoomUsers_MessageRoomId.Where(b => !b.ValidTo.HasValue)).ThenInclude(a => a.ApplicationUser).FirstOrDefaultAsync(a => a.RowId.Equals(id));

            group.MessageRoom.MessageRoomUsers_MessageRoomId.Remove(group.MessageRoom.MessageRoomUsers_MessageRoomId.Single(a => a.UserId.Equals(group.OwnerUserId)));

            ViewData["GroupInfo"] = group;
            return View("~/Views/Chat/Edit/Group.cshtml");
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Delete Member From Chat Group")]
        [ActionFunction("User Online Chat Group Management")]
        public async Task<IActionResult> RemoveGroupMember(string id)
        {
            var item = await db.MessageRoomUser.FirstOrDefaultAsync(a => a.RowId.Equals(id));
            if (item == null) return NotFound();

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
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Create)]
        [Display(Name = "Create Chat Group Member")]
        [ActionFunction("User Online Chat Group Management")]
        public async Task<IActionResult> CreateGroupMember(string groupRowId, string userId)
        {
            var messageGroup = await db.MessageGroup.AsNoTracking().FirstAsync(a => a.RowId.Equals(groupRowId));
            var member = new MessageRoomUser
            {
                UserId = userId,
                MessageRoomId = messageGroup.Id
            };

            db.Add(member);

            try
            {
                await db.SaveChangesAsync();
                return Json(new { rowId = member.RowId });
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }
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

            var group = await db.MessageGroup.FirstOrDefaultAsync(a => a.RowId.Equals(m.RowId));

            group.Title = m.Title;
            if (m.Avatar != null)
            {
                //uploading file without size and type limit for now
                var path = Path.Combine(_environment.WebRootPath, "img", "chat-groups");

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                var fileName = Path.GetRandomFileName() + Path.GetExtension(m.Avatar.FileName).ToLower();

                using var stream = new FileStream(Path.Combine(path, fileName), FileMode.Create);
                await m.Avatar.CopyToAsync(stream);

                if (!string.IsNullOrEmpty(group.Avatar))
                {
                    if (System.IO.File.Exists(Path.Combine(path, group.Avatar)))
                        System.IO.File.Delete(Path.Combine(path, group.Avatar));
                }

                group.Avatar = fileName;
            }

            db.Update(group);
            try
            {
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
                return RedirectToAction(nameof(UserGroups));
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Delete Chat Group")]
        [ActionFunction("User Online Chat Group Management")]
        public async Task<IActionResult> RemoveGroup(string id)
        {
            var group = await db.MessageGroup.FirstOrDefaultAsync(a => a.RowId.Equals(id));
            if (group == null) return Redirect(Request.Headers["Referer"].ToString());

            group.ValidTo = DateTime.Now;
            db.Update(group);
            try
            {
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
                return RedirectToAction(nameof(UserGroups));
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion

        #region AdminGroupManagement

        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Chat Group Manager")]
        [ActionFunction("System Online Chat Group Management")]
        public IActionResult GroupManager()
        {
            return View();
        }

        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Chat Group Manager Kendo Grid")]
        [ActionFunction("System Online Chat Group Management")]
        public async Task<IActionResult> GroupManager_Read([DataSourceRequest] DataSourceRequest request)
        {
            return Json(await db.MessageGroup.AsNoTracking().Include(a => a.ApplicationUser).Where(a => a.Type.Equals((byte)MessageGroupTypes.Public)).Select(a => new GroupManagerVM
            {
                Avatar = a.Avatar,
                OwnerName = a.ApplicationUser.Firstname + " " + a.ApplicationUser.Lastname,
                RowId = a.RowId,
                Title = a.Title,
                ValidFrom = a.ValidFrom
            }).OrderBy(a => a.Title).ToDataSourceResultAsync(request));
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

            List<string> selectedUsers = new();
            if (!string.IsNullOrWhiteSpace(m.SelectedUsers))
                selectedUsers = m.SelectedUsers.Split(',').ToList();

            selectedUsers.Add(userId);

            var room = new MessageRoom
            {
                StartedByUserId = userId
            };

            room.MessageGroup = new MessageGroup
            {
                MessageRoomId = room.Id,
                Type = (byte)MessageGroupTypes.Public,
                OwnerUserId = userId,
                Title = m.Title
            };


            room.MessageRoomUsers_MessageRoomId = new List<MessageRoomUser>();

            foreach (var user in selectedUsers)
            {
                room.MessageRoomUsers_MessageRoomId.Add(new MessageRoomUser
                {
                    MessageRoomId = room.Id,
                    UserId = user
                });
            }


            if (m.Avatar != null)
            {
                //uploading file without size and type limit for now
                var path = Path.Combine(_environment.WebRootPath, "img", "chat-groups");

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                var fileName = Path.GetRandomFileName() + Path.GetExtension(m.Avatar.FileName).ToLower();

                using var stream = new FileStream(Path.Combine(path, fileName), FileMode.Create);
                await m.Avatar.CopyToAsync(stream);

                room.MessageGroup.Avatar = fileName;
            }

            db.Add(room);

            try
            {
                await db.SaveChangesAsync();

                room.GroupId = room.MessageGroup.Id;

                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
                return RedirectToAction(nameof(GroupManager));
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }
            return View("~/Views/Chat/Create/PublicGroup.cshtml");
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.GetUpdate)]
        [Display(Name = "Edit Public Chat Group Page")]
        [ActionFunction("System Online Chat Group Management")]
        public async Task<IActionResult> EditPublicGroup(string id)
        {
            var group = await db.MessageGroup.Include(a => a.MessageRoom).ThenInclude(a => a.MessageRoomUsers_MessageRoomId.Where(b => !b.ValidTo.HasValue)).ThenInclude(a => a.ApplicationUser).FirstOrDefaultAsync(a => a.RowId.Equals(id));

            group.MessageRoom.MessageRoomUsers_MessageRoomId.Remove(group.MessageRoom.MessageRoomUsers_MessageRoomId.Single(a => a.UserId.Equals(group.OwnerUserId)));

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

            var group = await db.MessageGroup.FirstOrDefaultAsync(a => a.RowId.Equals(m.RowId));

            group.Title = m.Title;
            if (m.Avatar != null)
            {
                //uploading file without size and type limit for now
                var path = Path.Combine(_environment.WebRootPath, "img", "chat-groups");

                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);

                var fileName = Path.GetRandomFileName() + Path.GetExtension(m.Avatar.FileName).ToLower();

                using var stream = new FileStream(Path.Combine(path, fileName), FileMode.Create);
                await m.Avatar.CopyToAsync(stream);

                if (!string.IsNullOrEmpty(group.Avatar))
                {
                    if (System.IO.File.Exists(Path.Combine(path, group.Avatar)))
                        System.IO.File.Delete(Path.Combine(path, group.Avatar));
                }

                group.Avatar = fileName;
            }

            db.Update(group);
            try
            {
                await db.SaveChangesAsync();
                TempData.Put("Notification", _notification.GlobalSuccess());
                return RedirectToAction(nameof(GroupManager));
            }
            catch (Exception e)
            {
                TempData.Put("Notification", _notification.GlobalException(e));
            }
            return Redirect(Request.Headers["Referer"].ToString());
        }
        #endregion
    }
}
