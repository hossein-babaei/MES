using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Mvc.Controllers
{
    public class TemplateController : Controller
    {
        public IActionResult List()
        {
            return View();
        }

        public IActionResult EditForm()
        {
            return View();
        }

        public IActionResult TabbedForm()
        {
            return View();
        }
    }
}
