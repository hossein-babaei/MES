using Helpers;
using MES.Infra.Data.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Mvc.Controllers
{
    public class TemplateController : Controller
    {
        private readonly ApplicationDbContext db;

        public TemplateController(ApplicationDbContext context)
        {
            db = context;
        }

        public IActionResult List()
        {
            ViewData["Data"] = db.SystemLanguage.AsNoTracking().OrderBy(a => a.Id).ToPagedList(1, 15);
            return View();
        }

        public IActionResult EditForm()
        {
            GetCultures cultures = new();
            ViewData["CultureList"] = cultures.GetAll().OrderBy(a => a.Name).ToList();

            return View(db.SystemLanguage.Find(1L));
        }

        public IActionResult TabbedForm()
        {
            GetCultures cultures = new();
            ViewData["CultureList"] = cultures.GetAll().OrderBy(a => a.Name).ToList();

            return View(db.SystemLanguage.Find(1L));
        }
    }
}
