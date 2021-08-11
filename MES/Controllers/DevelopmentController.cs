using Helpers;
using MES.Domain.Models;
using MES.Infra.Data.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ReadDirectoryTag;
using ReadDirectoryTag.Models;
using RestSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace MES.Controllers
{
    [Authorize]
    public class DevelopmentController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IWebHostEnvironment _environment;
        private readonly UserManager<ApplicationUser> _userManager;

        public DevelopmentController(ApplicationDbContext context, IWebHostEnvironment environment, UserManager<ApplicationUser> userManager)
        {
            db = context;
            _environment = environment;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> UpdateSecurityTree()
        {
            var client = new RestClient("https://localhost:44387");

            string token = await ApiHelper.GetAuthToken(_userManager, User);
            var request = new RestRequest("api/SecurityTreeUpdate", Method.PUT).AddHeader("Authorization", token);
            var response = await client.ExecuteAsync(request);

            if (response.IsSuccessful && response.StatusCode.Equals(HttpStatusCode.OK))
                return Ok("Done");
            else
                return BadRequest();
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

        [HttpGet]
        [Display(Name = "Update Models")]
        public async Task<IActionResult> UpdateModels()
        {
            bool isChanged = false;
            var freshData = new List<ModelsOutput>();

            freshData.AddRange(ReadModels.GetAll(_environment.ContentRootPath + "\\Models"));
            ReadModels.Outputs = new List<ModelsOutput>();

            freshData.AddRange(ReadModels.GetAll(_environment.ContentRootPath.Replace("\\MES", "") + "\\MES\\MES.Domain\\Models"));
            ReadModels.Outputs = new List<ModelsOutput>();

            freshData = freshData.Where(a => a.Properties.Any()).ToList();
            var currentData = await db.SystemModel.Where(a => a.IsSystemic).Include(a => a.Properties).AsNoTracking().ToListAsync();

            foreach (var item in freshData)
            {
                if (currentData.Any(a => a.Name.Equals(item.Name) && a.Path.Equals(item.Path)))
                    currentData.Remove(currentData.Single(a => a.Name.Equals(item.Name) && a.Path.Equals(item.Path)));
                else
                {
                    var itemToAdd = new SystemModel
                    {
                        IsSystemic = true,
                        Name = item.Name,
                        Path = item.Path,
                        Properties = new List<SystemModelProperty>(),
                        DefaultSelectedProperty = item.Properties.First().Name
                    };

                    foreach (var prop in item.Properties)
                    {
                        itemToAdd.Properties.Add(new SystemModelProperty
                        {
                            Name = prop.Name,
                            Type = prop.Type,
                            SystemModelId = itemToAdd.Id
                        });
                    }

                    db.Add(itemToAdd);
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
