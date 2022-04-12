using MES.Application.Interfaces.System;
using MES.Application.Interfaces.Workflow;
using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Application.Library.Extensions;
using MES.Application.Library.Extenstions;
using MES.Application.ViewModels.System;
using MES.Domain.Base.Interfaces;
using MES.Domain.Models;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using RestSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Mvc.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class WorkflowController : Controller
    {
        private readonly IWebHostEnvironment _environment;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<MessageResource> _localizer;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWorkflowStepService _stepService;
        private readonly ISystemAttachmentService _systemAttachmentService;
        private readonly IWorkflowMessageService _messageService;
        private readonly IWorkflowRecipientService _recipientService;
        private readonly IWorkflowMessageCategoryService _messageCategoryService;

        public WorkflowController(IWebHostEnvironment environment, UserManager<ApplicationUser> userManager, IStringLocalizer<MessageResource> localizer, IUnitOfWork unitOfWork, IWorkflowStepService stepService, ISystemAttachmentService systemAttachmentService, IWorkflowMessageService messageService, IWorkflowRecipientService recipientService, IWorkflowMessageCategoryService messageCategoryService)
        {
            _environment = environment;
            _userManager = userManager;
            _localizer = localizer;
            _unitOfWork = unitOfWork;
            _stepService = stepService;
            _systemAttachmentService = systemAttachmentService;
            _messageService = messageService;
            _recipientService = recipientService;
            _messageCategoryService = messageCategoryService;
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Workflow List")]
        [ActionFunction("Workflow Messages")]
        public async Task<IActionResult> Index(string status)
        {
            string userId = _userManager.GetUserId(User);
            ViewData["Status"] = status;
            ViewData["UserId"] = userId;
            ViewData["Categories"] = await _messageCategoryService.GetByUserId(userId);
            ViewData["FunctionCategories"] = await _stepService.MakeCategoryFromFunctions(userId);

            return View(await _messageService.GetSidebar(1, 15, userId, EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Inbox").ToString(), EnumExtensions.GetEnumValue<WorkflowSystemicCategory>("Inbox").ToString(), string.IsNullOrWhiteSpace(status) ? "all" : status, false));
        }

        [HttpPost]
        public async Task<IActionResult> Index(int pageNumber, string requestType, string categoryRowId, string status, bool isDone)
        {
            ViewData["CategoryRowId"] = categoryRowId;
            return PartialView("_MessageSidebar", await _messageService.GetSidebar(pageNumber, 15, _userManager.GetUserId(User), requestType, categoryRowId, status, isDone));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Workflow Sidebar Search")]
        [ActionFunction("Workflow Messages")]
        public async Task<IActionResult> SidebarSearch(int pageNumber, string requestType, string categoryRowId, string status, string searchCategory, string keyword, bool isDone)
        {
            ViewData["CategoryRowId"] = categoryRowId;
            return PartialView("_MessageSidebar", await _messageService.SearchSidebar(pageNumber, 15, _userManager.GetUserId(User), requestType, categoryRowId, status, searchCategory, keyword, isDone));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Workflow Message Content")]
        [ActionFunction("Workflow Messages")]
        public async Task<IActionResult> GetMessageContent(string rowId, bool isUnread, string type)
        {
            if (string.IsNullOrEmpty(rowId))
                return BadRequest();

            if (isUnread)
            {
                string userId = _userManager.GetUserId(User);
                if (await _recipientService.CheckUserIdInReceivers(rowId, userId))
                {
                    await _recipientService.UpdateIsReadByMessageRowId(rowId, userId);
                    await _unitOfWork.CommitAsync();
                }
            }

            var data = await _messageService.GetMessageContent(rowId, type);

            if (type.Equals("Mail"))
                return PartialView("_MessageContentForMail", data);
            else
                return PartialView("_MessageContent", data);
        }

        [HttpDelete]
        [ActionType(SystemRouteTypes.Delete)]
        [Display(Name = "Delete Workflow Message")]
        [ActionFunction("Workflow Messages")]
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

            return PartialView("_Reply", await _messageService.GetMessageContent(rowId, "Workflow"));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Workflow Message Reply")]
        [ActionFunction("Workflow Messages")]
        public async Task<IActionResult> Reply(string rowId, string subject, string receiverId, string messageContent)
        {
            if (string.IsNullOrWhiteSpace(rowId) || string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(receiverId) || string.IsNullOrWhiteSpace(messageContent))
                return BadRequest();

            string userId = _userManager.GetUserId(User);

            var message = await _messageService.Find(rowId);
            if (message == null)
                return NotFound();

            var fileDetails = Request.Form["fileDetails[]"];
            var files = Request.Form.Files;
            List<string> fileIds = new();
            List<string> fileRowIds = new();

            if (files.Any())
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string fileRowId = Guid.NewGuid().ToString();
                    try
                    {
                        if (await _systemAttachmentService.CheckFileExistByModifiedDate(file, fileDetails[i]))
                        {
                            fileIds.Add(await _systemAttachmentService.FileIdAsStringByFile(file));
                        }
                        else
                        {
                            string path = System.IO.Path.Combine(_environment.WebRootPath, "workflow-attachments");

                            await _systemAttachmentService.CreateByFile(new CreateSystemAttachmentViewModel
                            {
                                WebRootPath = _environment.WebRootPath,
                                File = file,
                                LocationPath = path,
                                NewName = await FileUploader.Upload(file, path),
                                RowId = fileRowId,
                                Type = SystemAttachmentType.WorkflowMessage,
                                UploadedByUserId = userId,
                                ModifiedDateTimeUnix = fileDetails[i]
                            });
                            fileRowIds.Add(fileRowId);
                        }
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
                try
                {
                    await _unitOfWork.CommitAsync();
                }
                catch (Exception)
                {
                    throw;
                }
            }

            fileIds.AddRange(await _systemAttachmentService.GetListOfIdsByListOfRowIds(fileRowIds));
            string attachments = string.Join(',', fileIds);
            var result = await _messageService.SaveReply(userId, message.Id, message.WorkflowStepId, subject, receiverId, messageContent, attachments);
            if (!result.Any(a => a.Type.Equals(ViewNotificationTypes.error)))
                try
                {
                    await _unitOfWork.CommitAsync();
                    result.Add(new Application.Library.PresentationNotifier.PresentationNotifierModel
                    {
                        Description = _localizer[Application.Library.Messages.SuccessMessage.OperationSuccess],
                        Title = _localizer["Success"],
                        Type = ViewNotificationTypes.success
                    });

                }
                catch (Exception ex)
                {
                    //throw new System.Exception(ex.Message, ex.InnerException);
                    if (fileRowIds.Any())
                    {
                        foreach (var item in fileRowIds)
                            await _systemAttachmentService.Delete(item);

                        await _unitOfWork.CommitAsync();
                    }

                    result.Add(new Application.Library.PresentationNotifier.PresentationNotifierModel
                    {
                        Description = _localizer[ex.Message],
                        Title = _localizer["Exception"],
                        Type = ViewNotificationTypes.error
                    });
                }


            return Json(result);
        }

        [HttpGet]
        public async Task<IActionResult> Forward(string rowId)
        {
            if (string.IsNullOrWhiteSpace(rowId))
                return NotFound();

            ViewData["Receivers"] = await _userManager.Users.AsNoTracking().OrderBy(a => a.Firstname).ThenBy(a => a.Lastname).ToListAsync();

            return PartialView("_Forward", await _messageService.GetMessageContent(rowId, "Workflow"));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Workflow Message Forward")]
        [ActionFunction("Workflow Messages")]
        public async Task<IActionResult> Forward(string rowId, string subject, string receivers, string note, string preloadedAttachments)
        {
            if (string.IsNullOrWhiteSpace(rowId) || string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(receivers) || string.IsNullOrWhiteSpace(note))
                return BadRequest();

            string userId = _userManager.GetUserId(User);

            var message = await _messageService.Find(rowId);
            if (message == null)
                return NotFound();
            var fileDetails = Request.Form["fileDetails[]"];
            var files = Request.Form.Files;
            List<string> fileIds = new();
            List<string> fileRowIds = new();

            if (!string.IsNullOrWhiteSpace(preloadedAttachments))
            {
                var preloadeds = preloadedAttachments.Split(',').AsEnumerable();
                fileRowIds.AddRange(preloadeds);
            }

            if (files.Any())
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string fileRowId = Guid.NewGuid().ToString();
                    try
                    {
                        if (await _systemAttachmentService.CheckFileExistByModifiedDate(file, fileDetails[i]))
                        {
                            fileIds.Add(await _systemAttachmentService.FileIdAsStringByFile(file));
                        }
                        else
                        {
                            string path = System.IO.Path.Combine(_environment.WebRootPath, "workflow-attachments");
                            string newFileName = await FileUploader.Upload(file, path);
                            string extension = FileUploader.GetFileExtension(file);

                            await _systemAttachmentService.CreateByFile(new CreateSystemAttachmentViewModel
                            {
                                WebRootPath = _environment.WebRootPath,
                                File = file,
                                LocationPath = path,
                                NewName = newFileName,
                                RowId = fileRowId,
                                Type = SystemAttachmentType.WorkflowMessage,
                                UploadedByUserId = userId,
                                ModifiedDateTimeUnix = fileDetails[i]
                            });
                            fileRowIds.Add(fileRowId);
                        }
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
                try
                {
                    await _unitOfWork.CommitAsync();
                }
                catch (Exception)
                {
                    throw;
                }
            }

            fileIds.AddRange(await _systemAttachmentService.GetListOfIdsByListOfRowIds(fileRowIds));
            string attachments = string.Join(',', fileIds);
            var result = await _messageService.SaveForward(userId, message.Id, message.WorkflowStepId, subject, receivers, note, attachments);
            if (!result.Any(a => a.Type.Equals(ViewNotificationTypes.error)))
                try
                {
                    await _unitOfWork.CommitAsync();
                    result.Add(new Application.Library.PresentationNotifier.PresentationNotifierModel
                    {
                        Description = _localizer[Application.Library.Messages.SuccessMessage.OperationSuccess],
                        Title = _localizer["Success"],
                        Type = ViewNotificationTypes.success
                    });

                }
                catch (Exception ex)
                {
                    //throw new System.Exception(ex.Message, ex.InnerException);
                    if (fileRowIds.Any())
                    {
                        foreach (var item in fileRowIds)
                            await _systemAttachmentService.Delete(item);

                        await _unitOfWork.CommitAsync();
                    }

                    result.Add(new Application.Library.PresentationNotifier.PresentationNotifierModel
                    {
                        Description = _localizer[ex.Message],
                        Title = _localizer["Exception"],
                        Type = ViewNotificationTypes.error
                    });
                }


            return Json(result);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Workflow Step Diagram")]
        [ActionFunction("Workflow Messages")]
        public async Task<IActionResult> WorkflowStepDiagram(string messageRowId)
        {
            if (string.IsNullOrWhiteSpace(messageRowId))
                return NotFound();

            return PartialView("_WorkflowStepDiagram", await _stepService.WorkflowStepDiagram(messageRowId));
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Change Message IsRead Status")]
        [ActionFunction("Workflow Messages")]
        public async Task<IActionResult> ChangeMessageIsRead(string messageRowId)
        {
            if (string.IsNullOrWhiteSpace(messageRowId))
                return BadRequest();

            string status = "success";

            var result = await _recipientService.ChangeIsRead(messageRowId, _userManager.GetUserId(User));
            if (!result.Any(a => a.Type.Equals(ViewNotificationTypes.error)))
                try
                {
                    await _unitOfWork.CommitAsync();
                }
                catch (Exception ex)
                {
                    status = "error";
                    result.Add(new Application.Library.PresentationNotifier.PresentationNotifierModel
                    {
                        Description = _localizer[ex.Message],
                        Title = _localizer["Exception"],
                        Type = ViewNotificationTypes.error
                    });
                }

            return Json(new { status, message = result });
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Workflow Message Move To Folder (Category)")]
        [ActionFunction("Workflow Messages")]
        public async Task<IActionResult> MoveToFolder(string messageRowId, string destinationType, string categoryRowId)
        {
            if (string.IsNullOrWhiteSpace(messageRowId) || string.IsNullOrWhiteSpace(destinationType) || string.IsNullOrWhiteSpace(categoryRowId))
                return BadRequest();

            string status = "success";

            var result = await _recipientService.MoveToFolder(messageRowId, destinationType, categoryRowId, _userManager.GetUserId(User));
            if (!result.Any(a => a.Type.Equals(ViewNotificationTypes.error)))
                try
                {
                    await _unitOfWork.CommitAsync();
                }
                catch (Exception ex)
                {
                    status = "error";
                    result.Add(new Application.Library.PresentationNotifier.PresentationNotifierModel
                    {
                        Description = _localizer[ex.Message],
                        Title = _localizer["Exception"],
                        Type = ViewNotificationTypes.error
                    });
                }

            return Json(new { status, message = result });
        }

        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Workflow Message Move To Folder (Category)")]
        [ActionFunction("Workflow Messages")]
        public IActionResult ProcessItem(string url)
        {
            var authCoockie = HttpContext.Request.Cookies[".AspNetCore.Identity.Application"];

            var client = new RestClient("https://localhost:44351/");
            var request = new RestRequest(url, Method.GET).AddCookie(".AspNetCore.Identity.Application", authCoockie);
            var result = client.Get(request);

            if (result.IsSuccessful)
            {
                var content = result.Content;
                if (content.Contains("modal-dialog"))
                {
                    ViewData["Data"] = content.Replace("<button class=\"close\" type=\"button\" data-dismiss=\"modal\" aria-label=\"Close\"><span aria-hidden=\"true\">×</span></button>", "")
                        .Replace("<button class=\"btn btn-secondary\" type=\"button\" data-dismiss=\"modal\">Close</button>", "");
                    return View("RenderPartial");
                }
                else
                    return Content(content);
            }

            return NotFound();
        }
    }
}
