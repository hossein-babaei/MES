using Helpers;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using MES.Attributes;
using MES.Data;
using MES.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Controllers
{
    public class ManagementController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IWebHostEnvironment _environment;
        private readonly GenerateViewNotification _notification;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<MessageResource> _localizer;
        private readonly string culture = CultureInfo.CurrentCulture.Name;

        public ManagementController(
            ApplicationDbContext context,
            IWebHostEnvironment environment,
            GenerateViewNotification notification,
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<MessageResource> localizer)
        {
            db = context;
            _environment = environment;
            _notification = notification;
            _roleManager = roleManager;
            _userManager = userManager;
            _localizer = localizer;
        }

        
    }
}
