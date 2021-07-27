using MES.Controllers;
using MES.Domain.Models;
using MES.Domain.Models.Message;
using MES.Infra.Data.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext db;
        private readonly ILogger<ChatHub> _logger;
        private readonly UserManager<ApplicationUser> _userManager;

        public ChatHub(ApplicationDbContext context, ILogger<ChatHub> logger, UserManager<ApplicationUser> userManager)
        {
            db = context;
            _logger = logger;
            _userManager = userManager;
        }

        public async Task SendMessageToGroup(string groupName, string type, string itemId, string message)
        {
            await Clients.OthersInGroup(groupName).SendAsync("ReceiveMessage", message, type == "Group" ? itemId : _userManager.GetUserId(Context.User));
        }

        public async Task UpdateSidebar(string type, string itemId, string roomId)
        {
            await Clients.Others.SendAsync("UpdateSidebar", roomId, type == "Group" ? itemId : _userManager.GetUserId(Context.User));
        }

        public async Task SetClientMessgeRead(string roomId)
        {
            await Clients.OthersInGroup(roomId).SendAsync("SetClientMessgeRead");
        }

        //public async Task SendMessage(string user, string message)
        //{
        //    await Clients.All.SendAsync("ReceiveMessage", user, message);
        //}

        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        }

        public async Task UserStatus(string connectionId, string userId, bool status)
        {
            await Clients.AllExcept(connectionId).SendAsync("UserStatus", status, userId);
        }

        public async Task SendToUser(string userName, string message)
        {
            await Clients.Group(userName).SendAsync("", message);
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var connId = Context.ConnectionId;
            var userId = _userManager.GetUserId(Context.User);

            // expired
            var statusDetail = await db.MessageUsersStatuses.SingleOrDefaultAsync(a => a.UserId.Equals(userId));

            statusDetail.ConnectionId = connId;
            statusDetail.LastSeen = DateTime.Now;
            statusDetail.IsOnline = false;

            db.Update(statusDetail);
            try
            {
                await db.SaveChangesAsync();
                await UserStatus(connId, userId, false);
            }
            catch (Exception) { }
            //

            await Groups.RemoveFromGroupAsync(connId, Context.User.Identity.Name);

            //removing from room status
            var roomStatus = ChatController.RoomStatuses.SingleOrDefault(a => a.UserId.Equals(userId));
            if (roomStatus != null)
                ChatController.RoomStatuses.Remove(roomStatus);

            await base.OnDisconnectedAsync(exception);
        }

        public override async Task OnConnectedAsync()
        {
            var connId = Context.ConnectionId;
            var userId = _userManager.GetUserId(Context.User);

            var statusDetail = await db.MessageUsersStatuses.SingleOrDefaultAsync(a => a.UserId.Equals(userId));
            if (statusDetail == null)
            {
                db.Add(new MessageUsersStatus
                {
                    UserId = userId,
                    ConnectionId = connId,
                    IsOnline = true,
                    LastSeen = DateTime.Now
                });
            }
            else
            {
                statusDetail.ConnectionId = connId;
                statusDetail.LastSeen = DateTime.Now;

                if (!statusDetail.IsOnline)
                    statusDetail.IsOnline = true;

                db.Update(statusDetail);
            }
            try
            {
                await db.SaveChangesAsync();
                await UserStatus(connId, userId, true);
            }
            catch (Exception) { }

            await Groups.AddToGroupAsync(connId, Context.User.Identity.Name);

            await base.OnConnectedAsync();
        }
    }
}
