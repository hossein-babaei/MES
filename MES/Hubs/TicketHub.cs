using MES.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace MES.Hubs
{
    //[Authorize]
    public class TicketHub : Hub
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public TicketHub(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task SendToDialog(string receiverId, string message, string roomId)
        {
            await Clients.OthersInGroup(receiverId).SendAsync("DialogMessage", message, roomId);
        }

        public async Task SendFileToDialog(string receiverId, string fileName, string url, string roomId)
        {
            await Clients.OthersInGroup(receiverId).SendAsync("BuildDialogMessageWithAttachment", fileName, url, roomId);
        }

        public async Task SendTextMessage(string groupName, string message, string senderName)
        {
            await Clients.OthersInGroup(groupName).SendAsync("BuildMessage", message, senderName);
        }

        public async Task SendTextMessageToPage(string groupName, string message)
        {
            var user = await _userManager.FindByIdAsync(_userManager.GetUserId(Context.User));
            await Clients.OthersInGroup(groupName).SendAsync("BuildMessage", message, user.Firstname + " " + user.Lastname);
        }

        public async Task SendFile(string groupName, string senderName, string fileName, string url)
        {
            await Clients.OthersInGroup(groupName).SendAsync("BuildMessageWithAttachment", senderName, fileName, url);
        }

        public async Task SendFileToPage(string groupName, string fileName, string url)
        {
            var user = await _userManager.FindByIdAsync(_userManager.GetUserId(Context.User));
            await Clients.OthersInGroup(groupName).SendAsync("BuildMessageWithAttachment", user.Firstname + " " + user.Lastname, fileName, url);
        }

        public async Task SendMessageToGroup(string groupName, string message)
        {
            await Clients.OthersInGroup(groupName).SendAsync("ReceiveMessage", message);
        }

        public async Task JoinGroup(string groupName)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }

        public async Task LeaveGroup(string groupName)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupName);
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            if (Context.User.Identity.IsAuthenticated)
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, _userManager.GetUserId(Context.User));
            else
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, Context.GetHttpContext().Request.Cookies["Activity"]);

            await base.OnDisconnectedAsync(exception);
        }

        public override async Task OnConnectedAsync()
        {
            if (Context.User.Identity.IsAuthenticated)
                await Groups.AddToGroupAsync(Context.ConnectionId, _userManager.GetUserId(Context.User));
            else
                await Groups.AddToGroupAsync(Context.ConnectionId, Context.GetHttpContext().Request.Cookies["Activity"]);
            

            await base.OnConnectedAsync();
        }
    }
}
