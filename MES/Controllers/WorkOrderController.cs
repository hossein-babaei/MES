using Helpers;
using MES.Infra.Data.Context;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Controllers
{
    public class WorkOrderController : Controller
    {
        private readonly ApplicationDbContext _db;
        public WorkOrderController(ApplicationDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            var a = new HelpDocument();


            a.GetHelpFeildHtmlDoc(_db, 1);
            a.ExportToPdf();
            return View();
        }
    }
}
