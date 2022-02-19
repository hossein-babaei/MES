using Helpers;
using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Library.Extensions;
using MES.Application.Library.StaticContents;
using MES.Domain.Base.Interfaces;
using MES.Domain.Models;
using MES.Domain.Models.System;
using MES.Infra.Data.Context;
using MES.Infra.Data.MongoClient;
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
using System.Globalization;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace MES.Controllers
{
    [Authorize]
    public class DevelopmentController : Controller
    {
        private readonly ApplicationDbContext db;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _environment;
        private readonly ISystemDatabaseViewService _databaseViewService;
        private readonly UserManager<ApplicationUser> _userManager;

        public DevelopmentController(ApplicationDbContext context, IUnitOfWork unitOfWork, IWebHostEnvironment environment, ISystemDatabaseViewService databaseViewService, UserManager<ApplicationUser> userManager)
        {
            db = context;
            _unitOfWork = unitOfWork;
            _environment = environment;
            _databaseViewService = databaseViewService;
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> UpdateDatabaseViewTable()
        {
            var result = await _databaseViewService.UpdateMongoDbViews();
            if (result.Any(a => a.Type == Application.Library.Enums.ViewNotificationTypes.error))
                return Ok(@$"{result.First(a => a.Type == Application.Library.Enums.ViewNotificationTypes.error).Description}");

            try
            {
                await _unitOfWork.CommitAsync();
            }
            catch (Exception)
            {
                throw;
            }

            if (!Request.Headers["Referer"].Any())
                return Ok("Done");
            else
                return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        public async Task<IActionResult> UpdateMongoDbViews()
        {
            var mongoDriver = new MongoDriver();
            var mongoViews = MongoViews.LogMonitor_View();
            try
            {
                await mongoDriver.CreateMongoViewAsync(mongoViews);

                if (!Request.Headers["Referer"].Any())
                    return Ok("Done");
                else
                    return Redirect(Request.Headers["Referer"].ToString());
            }
            catch (Exception ex)
            {
                return Ok(@$"{ex.InnerException}\c\n{ex.Message}");
            }
        }

        [HttpGet]
        public async Task<IActionResult> UpdateClientSideTranslates()
        {
            var currentLanguageName = CultureInfo.CurrentCulture.Name;
            var keys = ClientSideTranslateKeyList.Get();

            var languages = await db.SystemLanguage.AsNoTracking().Where(a => a.IsActive).Select(a => new { a.Id, a.Name }).ToListAsync();
            var currentLanguageId = languages.Where(b => b.Name.Equals(currentLanguageName)).Select(b => b.Id).First();
            var data = await db.SystemTranslate.AsNoTracking().Where(a => a.LanguageId.Equals(currentLanguageId) &&
            keys.Contains(a.Key)).ToListAsync();

            bool isChanged = false;
            foreach (var key in keys)
            {
                var item = data.SingleOrDefault(a => a.Key.Equals(key));
                if (item == null)
                {
                    foreach (var lang in languages)
                    {
                        db.Add(new SystemTranslate
                        {
                            LanguageId = lang.Id,
                            Key = key,
                            Type = Application.Library.Enums.SystemTranslateTypes.ViewsAndContents,
                            SystemType = Application.Library.Enums.SystemTranslateSystemTypes.ViewsAndContents,
                            Value = lang.Name.Equals("en-US") ? key : string.Empty
                        });
                    }
                    isChanged = true;
                }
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
            List<SystemRoute> routesToBeUpdate = new();

            #region Modules

            var currentModules = await db.SystemModule.AsNoTracking().ToListAsync();
            var freshModules = freshData.Select(a => a.ModuleName).Distinct().Where(a => !string.IsNullOrWhiteSpace(a));

            var modulesToRemove = currentModules.Select(o => o.ShallowCopy()).Where(a => !freshModules.Contains(a.Name));
            if (modulesToRemove.Any())
            {
                foreach (var item in modulesToRemove)
                    currentModules.Remove(item);

                db.RemoveRange(modulesToRemove);

                await db.SaveChangesAsync();
            }

            var modulesToCreate = freshModules.Where(a => !currentModules.Select(a => a.Name).Contains(a));
            if (modulesToCreate.Any())
                foreach (var module in modulesToCreate)
                {
                    var newModule = new SystemModule
                    {
                        Code = "0",
                        Name = module,
                        ShortName = ""
                    };
                    db.Add(newModule);
                    await db.SaveChangesAsync();
                    currentModules.Add(newModule);
                }
            #endregion

            #region SubModules

            var currentSubModules = await db.SystemSubModule.AsNoTracking().ToListAsync();
            var freshSubModules = freshData.Select(a => new { a.ModuleName, a.SubModuleName, a.SubModuleShortName }).Distinct();

            var subModulesToRemove = currentSubModules.Select(o => o.ShallowCopy()).Where(a => !freshSubModules.Select(a => a.SubModuleName).Contains(a.Name));
            if (subModulesToRemove.Any())
            {
                foreach (var item in subModulesToRemove)
                    currentSubModules.Remove(item);

                db.RemoveRange(subModulesToRemove);

                await db.SaveChangesAsync();
            }

            var subModulesToCreate = freshSubModules.Where(a => !currentSubModules.Select(a => a.Name).Contains(a.SubModuleName));
            if (subModulesToCreate.Any())
                foreach (var subModule in subModulesToCreate)
                {
                    var newSubModule = new SystemSubModule
                    {
                        Code = "0",
                        Name = subModule.SubModuleName,
                        ShortName = subModule.SubModuleShortName,
                        Note = "",
                        ModuleId = currentModules.Where(a => a.Name.Equals(subModule.ModuleName)).Select(a => a.Id).Single()
                    };
                    db.Add(newSubModule);
                    await db.SaveChangesAsync();
                    currentSubModules.Add(newSubModule);
                }
            #endregion

            #region Functions

            string userId = _userManager.GetUserId(User);
            var currentFunctions = await db.SystemFunction.AsNoTracking().ToListAsync();
            var freshFunctions = freshData.Select(a => new { a.SubModuleName, a.SubModuleShortName, a.FunctionName }).Distinct();

            var functionsToRemove = currentFunctions.Select(o => o.ShallowCopy()).Where(a => !freshFunctions.Select(a => a.FunctionName).Contains(a.Name));
            if (functionsToRemove.Any())
            {
                foreach (var item in functionsToRemove)
                    currentFunctions.Remove(item);

                db.RemoveRange(functionsToRemove);

                await db.SaveChangesAsync();
            }

            var functionsToCreate = freshFunctions.Where(a => !currentFunctions.Select(a => a.Name).Contains(a.SubModuleName));
            if (functionsToCreate.Any())
                foreach (var function in functionsToCreate)
                {
                    var newFunction = new SystemFunction
                    {
                        Code = "0",
                        Name = function.FunctionName,
                        Predecessor = 0,
                        CreateDate = DateTime.Now,
                        CreatorId = userId,
                        SubModuleId = currentSubModules.Where(a => a.Name.Equals(function.SubModuleName)).Select(a => a.Id).Single()
                    };
                    db.Add(newFunction);
                    await db.SaveChangesAsync();
                    currentFunctions.Add(newFunction);
                }
            #endregion

            foreach (var item in freshData)
            {
                long functionId = currentFunctions.Single(a => a.Name == item.FunctionName).Id;

                if (currentData.Any(a => a.ActionName.Equals(item.ActionName) && a.ControllerName.Equals(item.ControllerName) && a.Type.Equals(item.Type)))
                {
                    var currentItem = currentData.Single(a => a.ActionName.Equals(item.ActionName) && a.ControllerName.Equals(item.ControllerName) && a.Type.Equals(item.Type));

                    if (!currentItem.FunctionId.HasValue)
                        currentItem.FunctionId = functionId;
                    else if (!currentItem.FunctionId.Value.Equals(functionId))
                        currentItem.FunctionId = functionId;

                    routesToBeUpdate.Add(currentItem);

                    currentData.Remove(currentItem);
                }
                else
                {
                    var itemToAdd = new SystemRoute
                    {
                        ActionName = item.ActionName,
                        ControllerName = item.ControllerName,
                        DisplayName = item.DisplayName,
                        Type = item.Type,
                        FunctionId = functionId
                    };

                    db.Add(itemToAdd);
                    isChanged = true;
                }

            }

            if (currentData.Any())
            {
                //delete from navigation map
                db.RemoveRange(db.NavigationMap.Where(a => a.RouteId.HasValue && currentData.Select(a => a.Id).ToList().Contains(a.RouteId.Value)));
                //

                db.RemoveRange(currentData.AsEnumerable());
                isChanged = true;
            }

            if (routesToBeUpdate.Any())
            {
                db.UpdateRange(routesToBeUpdate.AsEnumerable());
                isChanged = true;
            }

            if (isChanged)
            {
                try
                {
                    await db.SaveChangesAsync();
                    db.Database.ExecuteSqlRaw("Delete SystemFunction where Id not in (Select SystemSecurityRoutes.FunctionId From SystemSecurityRoutes)");
                    await ReviewUserPermissions(currentModules, currentSubModules, currentFunctions);
                }
                catch (Exception e)
                {
                    throw;
                }
            }


            if (Request.Headers["Referer"] == "")
                return Ok("Done");
            else
                return Redirect(Request.Headers["Referer"].ToString());
        }

        private async Task ReviewUserPermissions(List<SystemModule> modules, List<SystemSubModule> subModules, List<SystemFunction> functions)
        {
            var permissions = await db.SystemSecurityUserPermissions.Include(a => a.Types_UserPermissionId).AsNoTracking().ToListAsync();

            var permissionsToRemove = permissions.Where(a => 
            (a.FunctionId.HasValue && !functions.Select(b => b.Id).Contains(a.FunctionId.Value)) ||
            (a.SubModuleId.HasValue && !subModules.Select(b => b.Id).Contains(a.SubModuleId.Value)) ||
            (a.ModuleId.HasValue && !modules.Select(b => b.Id).Contains(a.ModuleId.Value)));

            db.RemoveRange(permissionsToRemove.Select(a => a.Types_UserPermissionId));
            db.RemoveRange(permissionsToRemove);


            var userIdList = await db.ApplicationUser.AsNoTracking().Select(a => a.Id).ToListAsync();

            foreach (var userId in userIdList)
            {
                foreach (var module in modules)
                {
                    if(!permissions.Any(a => a.UserId.Equals(userId) && a.ModuleId.HasValue && a.ModuleId.Equals(module.Id)))
                    {
                        var userPermission = new SystemSecurityUserPermission
                        {
                            ParentId = null,
                            ModuleId = module.Id,
                            UserId = userId,
                            RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString(),
                            TreeId = "/"
                        };
                        userPermission.Types_UserPermissionId = new List<SystemSecurityUserPermissionType>
                            {
                                new SystemSecurityUserPermissionType
                                {
                                    SystemSecurityUserPermission = userPermission,
                                    Type = SystemPermissionTypes.NotSet
                                }
                            };

                        db.Add(userPermission);
                        permissions.Add(userPermission);
                    }
                }

                foreach (var subModule in subModules)
                {
                    if (!permissions.Any(a => a.UserId.Equals(userId) && a.SubModuleId.HasValue && a.SubModuleId.Value.Equals(subModule.Id)))
                    {
                        var module = permissions.Single(a => a.UserId.Equals(userId) && a.ModuleId.HasValue && a.ModuleId.Value.Equals(subModule.ModuleId));
                        var userPermission = new SystemSecurityUserPermission
                        {
                            Parent = module,
                            SubModuleId = subModule.Id,
                            UserId = userId,
                            RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString(),
                            TreeId = "/"
                        };
                        userPermission.Types_UserPermissionId = new List<SystemSecurityUserPermissionType>
                            {
                                new SystemSecurityUserPermissionType
                                {
                                    SystemSecurityUserPermission = userPermission,
                                    Type = SystemPermissionTypes.NotSet
                                }
                            };

                        db.Add(userPermission);
                        permissions.Add(userPermission);
                    }
                }

                foreach (var function in functions)
                {
                    if (!permissions.Any(a => a.UserId.Equals(userId) && a.FunctionId.HasValue && a.FunctionId.Value.Equals(function.Id)))
                    {
                        var subModule = permissions.Single(a => a.UserId.Equals(userId) && a.SubModuleId.HasValue && a.SubModuleId.Value.Equals(function.SubModuleId));
                        var userPermission = new SystemSecurityUserPermission
                        {
                            Parent = subModule,
                            FunctionId = function.Id,
                            UserId = userId,
                            RolePermissionType = ((byte)SystemPermissionTypes.Deny).ToString(),
                            TreeId = "/"
                        };
                        userPermission.Types_UserPermissionId = new List<SystemSecurityUserPermissionType>
                            {
                                new SystemSecurityUserPermissionType
                                {
                                    SystemSecurityUserPermission = userPermission,
                                    Type = SystemPermissionTypes.NotSet
                                }
                            };

                        db.Add(userPermission);
                        permissions.Add(userPermission);
                    }
                }
            }

            await db.SaveChangesAsync();
            await db.Database.ExecuteSqlRawAsync($"Update SystemSecurityUserPermissions Set TreeId = dbo.CreateSecurityUserPermissionTreeId(Id) where TreeId='/'");
        }

        [HttpGet]
        [Display(Name = "Update Enums")]
        public async Task<IActionResult> UpdateEnums()
        {
            ReadEnums.Outputs = new List<EnumsOutput>();
            var freshData = ReadEnums.GetAll(_environment.ContentRootPath.Remove(_environment.ContentRootPath.Length - 4) + "\\MES.Application.Library\\Enums");

            var currentData = await db.SystemEnum.Include(a => a.SystemEnumValues_EnumId).AsNoTracking().ToListAsync();

            //add new data
            foreach (var item in freshData)
            {
                SystemEnum itemToAdd;

                if (currentData.Any(a => a.Name.Equals(item.Name)))
                    itemToAdd = currentData.First(a => a.Name.Equals(item.Name));

                else
                {
                    itemToAdd = new SystemEnum
                    {
                        Name = item.Name,
                        SystemEnumValues_EnumId = new List<SystemEnumValue>()
                    };
                    db.Add(itemToAdd);
                }

                foreach (var value in item.Values)
                    if (!itemToAdd.SystemEnumValues_EnumId.Any(a => a.EnumValName == value.EnumValName))
                        itemToAdd.SystemEnumValues_EnumId.Add(new SystemEnumValue
                        {
                            EnumValName = value.EnumValName,
                            EnumValValue = value.EnumValValue
                        });

            }

            //delete unused data
            foreach (var current in currentData)
            {
                var freshD = freshData.Where(a => a.Name.Equals(current.Name));
                if (!freshD.Any())
                    db.Remove(current);
                else
                    foreach (var value in current.SystemEnumValues_EnumId)
                        if (!freshD.Any(a => a.Values.Any(p => p.EnumValName == value.EnumValName)))
                            db.Remove(value);
            }

            try
            {
                await db.SaveChangesAsync();
                if (!Request.Headers["Referer"].Any())
                    return Ok("Done");
                else
                    return Redirect(Request.Headers["Referer"].ToString());
            }
            catch (Exception ex)
            {
                return Ok(@$"{ex.InnerException}\c\n{ex.Message}");
            }
        }

        #region Update Models
        [HttpGet]
        [Display(Name = "Update Search Models")]
        public async Task<IActionResult> UpdateSearchModels()
        {
            try
            {
                var freshData = ReadSearchModels.GetAll(_environment.ContentRootPath.Remove(_environment.ContentRootPath.Length - 4) + "\\MES.Application\\SearchModels");

                var currentData = await db.SystemSearchModel.Include(o => o.Properties_SystemSearchModelId).ToListAsync();

                #region Create Or Update Section

                foreach (var item in freshData)
                {
                    SystemSearchModel itemToAdd;

                    if (currentData.Any(a => a.Name.Equals(item.Name) && a.Path.Equals(item.Path)))
                    {
                        itemToAdd = currentData.First(a => a.Name.Equals(item.Name) && a.Path.Equals(item.Path));
                        if (itemToAdd.Namespace != item.Namespace)
                            itemToAdd.Namespace = item.Namespace;

                        if (itemToAdd.AutoCompletePath != item.AutoCompletePath)
                            itemToAdd.AutoCompletePath = item.AutoCompletePath;

                        if (!string.IsNullOrWhiteSpace(item.DefaultSelectedProperty) && itemToAdd.DefaultSelectedProperty != item.DefaultSelectedProperty)
                            itemToAdd.DefaultSelectedProperty = item.DefaultSelectedProperty;

                        if (itemToAdd.SearchPath != item.SearchPath)
                            itemToAdd.SearchPath = item.SearchPath;
                    }
                    else
                    {
                        itemToAdd = new SystemSearchModel
                        {
                            AutoCompletePath = item.AutoCompletePath,
                            SearchPath = item.SearchPath,
                            Name = item.Name,
                            Path = item.Path,
                            Namespace = item.Namespace,
                            Properties_SystemSearchModelId = new List<SystemSearchModelProperty>(),
                            DefaultSelectedProperty = item.Properties.Any() ? !string.IsNullOrWhiteSpace(item.DefaultSelectedProperty) ? item.DefaultSelectedProperty : item.Properties.First().Name : ""
                        };
                        db.Add(itemToAdd);
                    }

                    foreach (var prop in item.Properties)
                        if (!prop.Name.Equals("RowVersion") && !prop.Name.Equals("RowId"))
                            if (!itemToAdd.Properties_SystemSearchModelId.Any(o => o.Name == prop.Name))
                            {
                                if (!prop.Type.Equals("IFormFile") && !prop.Type.Contains("[]"))
                                    itemToAdd.Properties_SystemSearchModelId.Add(new SystemSearchModelProperty
                                    {
                                        Name = prop.Name,
                                        Type = prop.Type.Replace("?", ""),
                                        RelationType = prop.RelationType,
                                        SystemSearchModelId = itemToAdd.Id
                                    });
                            }
                            else
                            {
                                var property = itemToAdd.Properties_SystemSearchModelId.Where(o => o.Name == prop.Name).FirstOrDefault();

                                if (property.Type != prop.Type)
                                    property.Type = prop.Type;

                                if (property.RelationType != prop.RelationType)
                                    property.RelationType = prop.RelationType;

                                if (property.AutoCompleteStatus != prop.AutoCompleteStatus)
                                    property.AutoCompleteStatus = prop.AutoCompleteStatus;
                            }
                }
                #endregion

                #region Delete Section

                foreach (var currentD in currentData)
                {
                    var freshD = freshData.Where(o => o.Name.Equals(currentD.Name));
                    if (!freshD.Any())
                        db.Remove(currentD);
                    else
                        foreach (var prop in currentD.Properties_SystemSearchModelId)
                            if (!freshD.Any(o => o.Properties.Any(p => p.Name == prop.Name)))
                                db.Remove(prop);
                }
                #endregion

                await db.SaveChangesAsync();

                if (!Request.Headers["Referer"].Any())
                    return Ok("Done");
                else
                    return Redirect(Request.Headers["Referer"].ToString());
            }
            catch (Exception ex)
            {
                return Ok(@$"{ex.InnerException}\c\n{ex.Message}");
            }
        }


        /// <summary>
        ///   This use to read models file from folder asign (using in advanced search) and save data to database.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Display(Name = "Update Models")]
        public async Task<IActionResult> UpdateModels()
        {
            try
            {
                var freshData = new List<ModelsOutput>();
                freshData = ReadAllModelFiles(freshData);

                var currentData = await db.SystemModel.Where(a => a.IsSystemic).Include(o => o.Properties_SystemModelId).ToListAsync();

                UpdateChangesAndAddNewModelData(freshData, currentData);
                DeleteModelDataNotExistsAnyMore(freshData, currentData);

                await db.Database.ExecuteSqlRawAsync("EXEC CreateModelRelationInfo");

                _ = await db.SaveChangesAsync();

                if (!Request.Headers["Referer"].Any())
                    return Ok("Done");
                else
                    return Redirect(Request.Headers["Referer"].ToString());
            }
            catch (Exception ex)
            {
                return Ok(@$"{ex.InnerException}\c\n{ex.Message}");
            }
        }

        private void DeleteModelDataNotExistsAnyMore(List<ModelsOutput> freshData, List<SystemModel> currentData)
        {
            foreach (var currentD in currentData)
            {
                var freshD = freshData.Where(o => o.Name.Equals(currentD.Name));
                if (!freshD.Any())
                    db.Remove(currentD);
                else
                    foreach (var prop in currentD.Properties_SystemModelId)
                        if (!freshD.Any(o => o.Properties.Any(p => p.Name == prop.Name)))
                            db.Remove(prop);
            }
        }

        private void UpdateChangesAndAddNewModelData(List<ModelsOutput> freshData, List<SystemModel> currentData)
        {
            foreach (var item in freshData)
            {
                SystemModel itemToAdd;

                if (currentData.Any(a => a.Name.Equals(item.Name) && a.Path.Equals(item.Path)))
                {
                    itemToAdd = currentData.First(a => a.Name.Equals(item.Name) && a.Path.Equals(item.Path));
                    if (itemToAdd.Namespace != item.Namespace)
                        itemToAdd.Namespace = item.Namespace;
                }
                else
                {
                    itemToAdd = new SystemModel
                    {
                        IsSystemic = true,
                        Name = item.Name,
                        Path = item.Path,
                        Namespace = item.Namespace,
                        Properties_SystemModelId = new List<SystemModelProperty>(),
                        DefaultSelectedProperty = item.Properties.First().Name
                    };
                    db.Add(itemToAdd);
                }

                foreach (var prop in item.Properties)
                    if (!prop.Name.Equals("RowVersion") && !prop.Name.Equals("RowId"))
                        if (!itemToAdd.Properties_SystemModelId.Any(o => o.Name == prop.Name))
                        {
                            if (!prop.Type.Equals("IFormFile") && !prop.Type.Contains("[]"))
                                itemToAdd.Properties_SystemModelId.Add(new SystemModelProperty
                                {
                                    Name = prop.Name,
                                    Type = prop.Type.Replace("?", ""),
                                    RelationType = prop.RelationType,
                                    SystemModelId = itemToAdd.Id
                                });
                        }
                        else
                        {
                            var property = itemToAdd.Properties_SystemModelId.Where(o => o.Name == prop.Name).FirstOrDefault();
                            if (property.Type != prop.Type)
                                property.Type = prop.Type;
                            if (property.RelationType != prop.RelationType)
                                property.RelationType = prop.RelationType;
                        }
            }
        }

        private List<ModelsOutput> ReadAllModelFiles(List<ModelsOutput> freshData)
        {

            ReadModels.GetAll(_environment.ContentRootPath.Remove(_environment.ContentRootPath.Length - 4) + "\\MES.Domain\\Commands");
            ReadModels.GetAll(_environment.ContentRootPath.Remove(_environment.ContentRootPath.Length - 4) + "\\MES.Domain\\DirectCommands");

            ReadModels.Outputs = new List<ModelsOutput>();

            ReadModels.GetAll(_environment.ContentRootPath + "\\Models");
            ReadModels.GetAll(_environment.ContentRootPath.Remove(_environment.ContentRootPath.Length - 4) + "\\MES.Domain\\Models");
            ReadModels.GetAll(_environment.ContentRootPath.Remove(_environment.ContentRootPath.Length - 4) + "\\MES.Domain\\Views");
            ReadModels.GetAll(_environment.ContentRootPath.Remove(_environment.ContentRootPath.Length - 4) + "\\MES.Application\\ViewModels");
            ReadModels.GetAll(_environment.ContentRootPath.Remove(_environment.ContentRootPath.Length - 4) + "\\MES.Infra.Data.MongoClient\\ViewModels");


            freshData.AddRange(ReadModels.Outputs);


            freshData = freshData.Where(a => a.Properties.Any()).ToList();
            return freshData;
        }
    }
    #endregion
}
