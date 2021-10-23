using MES.Application.Interfaces.Workflow;
using MES.Application.Library.Enums;
using MES.Application.Library.Extenstions;
using MES.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace MES.Mvc.Controllers
{
    public class WorkflowController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IWorkflowMessageService _messageService;
        private readonly IWorkflowRecipientService _recipientService;
        private readonly IWorkflowMessageCategoryService _messageCategoryService;

        public WorkflowController(UserManager<ApplicationUser> userManager, IWorkflowMessageService messageService, IWorkflowRecipientService recipientService, IWorkflowMessageCategoryService messageCategoryService)
        {
            _userManager = userManager;
            _messageService = messageService;
            _recipientService = recipientService;
            _messageCategoryService = messageCategoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            string userId = _userManager.GetUserId(User);
            ViewData["Categgories"] = await _messageCategoryService.GetByUserId(userId);

            return View(await _messageService.GetSidebar(1, 15, userId, EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Inbox").ToString(), "all"));
        }

        [HttpPost]
        public async Task<IActionResult> Index(int pageNumber, string categoryRowId, string status)
        {
            return PartialView("_MessageSidebar", await _messageService.GetSidebar(pageNumber, 15, _userManager.GetUserId(User), categoryRowId, status));
        }

        [HttpPost]
        public async Task<IActionResult> GetMessageContent(string rowId, bool isUnread)
        {
            if (string.IsNullOrEmpty(rowId))
                return BadRequest();

            if (isUnread)
               await _recipientService.UpdateIsReadByMessageRowId(rowId, _userManager.GetUserId(User));

            return PartialView("_MessageContent", await _messageService.GetMessageContent(rowId));
        }
    }
}
