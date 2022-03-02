using MES.Application.Interfaces.Message;
using MES.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace MES.Components
{
    public class UnreadMessageQuantity : ViewComponent
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IMessageRecipientService _messageRecipientService;

        public UnreadMessageQuantity(UserManager<ApplicationUser> userManager, IMessageRecipientService messageRecipientService)
        {
            _userManager = userManager;
            _messageRecipientService = messageRecipientService;
        }

        [Authorize]
        [ResponseCache(Duration = 60)]
        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewData["Quantity"] = await _messageRecipientService.GetUnreadMessageCount(_userManager.GetUserId(UserClaimsPrincipal));
            return View();
        }
    }
}
