using MES.Application.Interfaces.System;
using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Infra.Data.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Threading.Tasks;

namespace MES.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class DownloadController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IWebHostEnvironment _environment;
        private readonly ISystemAttachmentService _attachmentService;

        public DownloadController(ApplicationDbContext context, IWebHostEnvironment environment, ISystemAttachmentService attachmentService)
        {
            db = context;
            _environment = environment;
            _attachmentService = attachmentService;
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

            var item = await db.Message.AsNoTracking().FirstOrDefaultAsync(a => a.RowId.Equals(id));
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

            var item = await db.SupportTicketingMessage.AsNoTracking().FirstOrDefaultAsync(a => a.RowId.Equals(id));
            if (item == null)
                return NotFound();

            string path = Path.Combine(_environment.WebRootPath, "attachments", item.Attachment);

            if (!System.IO.File.Exists(path))
                return NotFound("File not found.");

            return File(System.IO.File.ReadAllBytes(path), "application/force-download", item.AttachmentName);
        }
    }
}
