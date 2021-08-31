using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MES.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CleanArch.Mvc.Controllers
{
    [Authorize]
    public class UniversityController : Controller
    {
        private ICourseService _courseService;

        public UniversityController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        // GET: /<controller>/
        public IActionResult Index()
        {
            return View(_courseService.GetCourses());
        }
    }
}
