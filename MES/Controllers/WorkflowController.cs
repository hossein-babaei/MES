using MES.Application.Interfaces.Workflow;
using MES.Application.Library.Enums;
using MES.Application.Library.Extenstions;
using MES.Domain.Base.Interfaces;
using MES.Domain.Models;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Threading.Tasks;

namespace MES.Mvc.Controllers
{
    public class WorkflowController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<MessageResource> _localizer;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWorkflowMessageService _messageService;
        private readonly IWorkflowRecipientService _recipientService;
        private readonly IWorkflowMessageCategoryService _messageCategoryService;

        public WorkflowController(UserManager<ApplicationUser> userManager, IStringLocalizer<MessageResource> localizer, IUnitOfWork unitOfWork, IWorkflowMessageService messageService, IWorkflowRecipientService recipientService, IWorkflowMessageCategoryService messageCategoryService)
        {
            _userManager = userManager;
            _localizer = localizer;
            _unitOfWork = unitOfWork;
            _messageService = messageService;
            _recipientService = recipientService;
            _messageCategoryService = messageCategoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string status)
        {
            string userId = _userManager.GetUserId(User);
            ViewData["Status"] = status;
            ViewData["Categories"] = await _messageCategoryService.GetByUserId(userId);

            return View(await _messageService.GetSidebar(1, 15, userId, EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Inbox").ToString(), string.IsNullOrWhiteSpace(status) ? "all" : status));
        }

        [HttpPost]
        public async Task<IActionResult> Index(int pageNumber, string categoryRowId, string status)
        {
            return PartialView("_MessageSidebar", await _messageService.GetSidebar(pageNumber, 15, _userManager.GetUserId(User), categoryRowId, status));
        }

        [HttpPost]
        public async Task<IActionResult> SidebarSearch(int pageNumber, string categoryRowId, string status, string searchCategory, string keyword)
        {
            return PartialView("_MessageSidebar", await _messageService.SearchSidebar(pageNumber, 15, _userManager.GetUserId(User), categoryRowId, status, searchCategory, keyword));
        }

        [HttpPost]
        public async Task<IActionResult> GetMessageContent(string rowId, bool isUnread)
        {
            if (string.IsNullOrEmpty(rowId))
                return BadRequest();

            if (isUnread)
            {
                await _recipientService.UpdateIsReadByMessageRowId(rowId, _userManager.GetUserId(User));
                await _unitOfWork.CommitAsync();
            }

            return PartialView("_MessageContent", await _messageService.GetMessageContent(rowId));
        }

        [HttpDelete]
        public async Task<IActionResult> DeleteWorkflowMessage(string rowId)
        {
            if (string.IsNullOrWhiteSpace(rowId))
                return NotFound();

            try
            {
                await _recipientService.UpdateIsDeletedByMessageRowId(rowId, _userManager.GetUserId(User));
                await _unitOfWork.CommitAsync();
                return Json(new { Message = _localizer["The operation was successful."].ToString(), Status = "success" });
            }
            catch (System.Exception e)
            {
                return Json(new { Message = e.Message, Status = "error" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> Reply(string rowId)
        {
            if (string.IsNullOrWhiteSpace(rowId))
                return NotFound();

            return PartialView("_Reply", await _messageService.GetMessageContent(rowId));
        }

        [HttpPost]
        public async Task<IActionResult> Reply(string rowId, string subject, string receiverId, string note)
        {
            if (string.IsNullOrWhiteSpace(rowId) || string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(receiverId) || string.IsNullOrWhiteSpace(note))
                return BadRequest();

            string userId = _userManager.GetUserId(User);
        }
    }
}
