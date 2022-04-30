using MES.Application.Interfaces.Message;
using MES.Application.Interfaces.SupportTicketing;
using MES.Application.Interfaces.System;
using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Domain.Base.Interfaces;
using MES.Hubs;
using MES.Mvc.Helpers;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Localization;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Threading.Tasks;

namespace MES.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class DownloadController : BaseController
    {
        private readonly IWebHostEnvironment _environment;
        private readonly ISystemAttachmentService _attachmentService;
        private readonly IMessageService _messageService;
        private readonly ISupportTicketingMessageService _supportTicketingMessageService;

        public DownloadController(IUnitOfWork unitOfWork, IStringLocalizer<MessageResource> localizer, IHubContext<SystemHub> systemHub, IWebHostEnvironment environment, ISystemAttachmentService attachmentService, IMessageService messageService, ISupportTicketingMessageService supportTicketingMessageService)
        : base(unitOfWork, systemHub, localizer)
        {
            _environment = environment;
            _attachmentService = attachmentService;
            _messageService = messageService;
            _supportTicketingMessageService = supportTicketingMessageService;
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Download System Attachment")]
        [ActionFunction("System Attachment")]
        public async Task<IActionResult> SystemAttachment(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var item = await _attachmentService.Find(id);
            if (item == null)
                return NotFound();

            string path = Path.Combine(_environment.WebRootPath, item.FileLocation.Replace('/', '\\'), item.Name);

            if (!System.IO.File.Exists(path))
                return NotFound("File not found.");

            return File(System.IO.File.ReadAllBytes(path), "application/force-download", item.FileName + item.FileExtension);
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Download Message Attachment")]
        [ActionFunction("System Messaging")]
        public async Task<IActionResult> MessageAttachment(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var item = await _messageService.Find(id);
            if (item == null)
                return NotFound();

            string path = Path.Combine(_environment.WebRootPath, "attachments", item.MessageFile);

            if (!System.IO.File.Exists(path))
                return NotFound("File not found.");

            return File(System.IO.File.ReadAllBytes(path), "application/force-download", item.MessageContent);
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Download Ticket Attachment")]
        [ActionFunction("System Support Ticket")]
        public async Task<IActionResult> TicketAttachment(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return NotFound();

            var item = await _supportTicketingMessageService.Find(id);
            if (item == null)
                return NotFound();

            string path = Path.Combine(_environment.WebRootPath, "attachments", item.Attachment);

            if (!System.IO.File.Exists(path))
                return NotFound("File not found.");

            return File(System.IO.File.ReadAllBytes(path), "application/force-download", item.AttachmentName);
        }
    }
}
