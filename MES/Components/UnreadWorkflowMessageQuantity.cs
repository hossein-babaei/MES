using MES.Application.Interfaces.Workflow;
using MES.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace MES.Components
{
    public class UnreadWorkflowMessageQuantity : ViewComponent
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWorkflowMessageService _workflowMessageService;

        public UnreadWorkflowMessageQuantity(UserManager<ApplicationUser> userManager, IWorkflowMessageService workflowMessageService)
        {
            _userManager = userManager;
            _workflowMessageService = workflowMessageService;
        }

        [Authorize]
        [ResponseCache(Duration = 60)]
        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewData["Quantity"] = await _workflowMessageService.UnreadWorkflowMessageCount(_userManager.GetUserId(UserClaimsPrincipal));
            return View();
        }
    }
}
