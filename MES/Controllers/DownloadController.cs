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
    [Authorize]
    public class DownloadController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IWebHostEnvironment _environment;

        public DownloadController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            db = context;
            _environment = environment;
        }

        [HttpGet]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Download Message Attachment")]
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
