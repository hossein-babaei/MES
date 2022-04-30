using MES.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Threading.Tasks;

namespace MES.Hubs
{
    [Authorize]
    public class SystemHub : Hub
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public SystemHub(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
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
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, _userManager.GetUserId(Context.User));

            var httpcontext = Context.GetHttpContext();
            var pname = httpcontext.Request.Query["path"]; 
            if (pname.Equals("/Account/UsersMonitor"))
                await LeaveGroup("UsersMonitor");

            await LeaveGroup(pname);

            await base.OnDisconnectedAsync(exception);
        }

        public override async Task OnConnectedAsync()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, _userManager.GetUserId(Context.User));

            var httpcontext = Context.GetHttpContext();
            var pname = httpcontext.Request.Query["path"];
            if (pname.Equals("/Account/UsersMonitor"))
                await JoinGroup("UsersMonitor");

            await JoinGroup(pname);

            await base.OnConnectedAsync();
        }
    }
}
