using Helpers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Controllers
{
    public class WorkOrderController : Controller
    {
        public IActionResult Index()
        {
            var a = new HelpDocument();
            return View();
        }
    }
}
