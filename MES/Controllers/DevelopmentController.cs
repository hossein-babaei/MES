using MES.Domain.Models;
using MES.Infra.Data.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReadDirectoryTag;
using ReadDirectoryTag.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Controllers
{
    [Authorize]
    public class DevelopmentController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IWebHostEnvironment _environment;

        public DevelopmentController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            db = context;
            _environment = environment;
        }

        [HttpGet]
        [Display(Name = "Update System Security Route")]
        public async Task<IActionResult> UpdateSecurityRoutes()
        {
            bool isChanged = false;
            var freshData = ReadControllers.GetAll(_environment.ContentRootPath);
            ReadControllers.Outputs = new List<ControllerOutput>();
            var currentData = await db.SystemSecurityRoutes.ToListAsync();

            foreach (var item in freshData)
            {
                if (currentData.Any(a => a.ActionName.Equals(item.ActionName) && a.ControllerName.Equals(item.ControllerName) && a.Type.Equals(item.Type)))
                {
                    currentData.Remove(currentData.Single(a => a.ActionName.Equals(item.ActionName) && a.ControllerName.Equals(item.ControllerName) && a.Type.Equals(item.Type)));
                }
                else
                {
                    var itemToAdd = freshData.Single(a => a.ActionName.Equals(item.ActionName) && a.ControllerName.Equals(item.ControllerName) && a.Type.Equals(item.Type));
                    db.Add(new SystemSecurityRoute
                    {
                        ActionName = itemToAdd.ActionName,
                        ControllerName = itemToAdd.ControllerName,
                        DisplayName = itemToAdd.DisplayName,
                        Type = itemToAdd.Type
                    });
                    isChanged = true;
                }
            }

            if (currentData.Any())
            {
                db.RemoveRange(currentData.AsEnumerable());
                isChanged = true;
            }

            if (isChanged)
            {
                try
                {
                    await db.SaveChangesAsync();
                }
                catch (Exception)
                {
                    throw;
                }
            }

            if (Request.Headers["Referer"] == "")
                return Ok("Done");
            else
                return Redirect(Request.Headers["Referer"].ToString());
        }
    }
}
