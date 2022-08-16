using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Library.Extensions;
using MES.Application.Library.StaticContents;
using MES.Application.Web.Security;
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
    [Authorize(Roles = "Admin")]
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

            if (!Request.Headers["Referer"].Any())
                return Ok("Done");
            else
                return Redirect(Request.Headers["Referer"].ToString());
        }

        [HttpGet]
        public async Task<IActionResult> UpdateSecurityTree()
        {
            var client = new RestClient("https://localhost:44387");

            string token = await ApiHelper.GetAuthToken(_userManager, User);
            var request = new RestRequest("api/SecurityTreeUpdate", Method.PUT).AddHeader("Authorization", token)
                .AddQueryParameter("permissionTypeForNewNodes", ((int)SystemPermissionTypes.Deny).ToString());
            var response = await client.ExecuteAsync(request);

            if (response.IsSuccessful && response.StatusCode.Equals(HttpStatusCode.OK))
                return Ok("Done");
            else
                return BadRequest();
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

                        if (itemToAdd.RelatedDomainModelName != item.RelatedDomainModelName)
                            itemToAdd.RelatedDomainModelName = item.RelatedDomainModelName;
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
                            RelatedDomainModelName = item.RelatedDomainModelName,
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
                                        SystemSearchModelId = itemToAdd.Id,
                                        LookupStatus = prop.LookupStatus,
                                        LookupDisplayValue = prop.LookupDisplayValue
                                    });
                            }
                            else
                            {
                                var property = itemToAdd.Properties_SystemSearchModelId.Where(o => o.Name == prop.Name).FirstOrDefault();

                                if (property.Type != prop.Type)
                                    property.Type = prop.Type;

                                if (property.RelationType != prop.RelationType)
                                    property.RelationType = prop.RelationType;

                                if (property.LookupStatus != prop.LookupStatus)
                                    property.LookupStatus = prop.LookupStatus;

                                if (property.LookupDisplayValue != prop.LookupDisplayValue)
                                    property.LookupDisplayValue = prop.LookupDisplayValue;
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


                UpdateChangesAndAddNewModelData(freshData, currentData, out List<SystemModel> newModels, out List<SystemModelProperty> newModelPeroperties);
                await DeleteModelDataNotExistsAnyMore(freshData, currentData);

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

        [HttpGet]
        [Display(Name = "Update System Security Route")]
        public async Task<IActionResult> UpdateSecurityRoutes()
        {
            bool isChanged = false;
            var freshData = ReadControllers.GetAll(_environment.ContentRootPath);
            ReadControllers.Outputs = new List<ControllerOutput>();

            var currentData = await db.SystemSecurityRoutes.ToListAsync();
            List<SystemRoute> routesToBeUpdate = new();

            var currentModules = await db.SystemModule.AsNoTracking().ToListAsync();
            var currentSubModules = await db.SystemSubModule.AsNoTracking().ToListAsync();
            var currentFunctions = await db.SystemFunction.AsNoTracking().ToListAsync();
            List<SystemFunction> functionsToBeRemove = new();

            var currentSystemModels = await db.SystemModel.AsNoTracking().ToListAsync();
            var currentFunctionModels = await db.SystemFunctionModel.AsNoTracking().ToListAsync();
            List<SystemFunctionModel> functionModelsToBeRemove = new();
            List<SystemFunctionModel> freshFunctionModels = new();

            #region Modules

            var freshModules = freshData.Select(a => a.ModuleName).Distinct().Where(a => !string.IsNullOrWhiteSpace(a));

            var modulesToRemove = currentModules.Select(o => o.ShallowCopy()).Where(a => !a.ValidTo.HasValue && !freshModules.Contains(a.Name)).ToList();
            if (modulesToRemove.Any())
            {
                foreach (var module in modulesToRemove)
                {
                    module.ValidTo = DateTime.Now;
                    currentModules.Remove(module);

                    var subList = currentSubModules.Select(o => o.ShallowCopy()).Where(a => !a.ValidTo.HasValue && a.ModuleId.Equals(module.Id)).ToList();
                    if (subList.Any())
                    {
                        foreach (var sub in subList)
                        {
                            sub.ValidTo = DateTime.Now;
                            currentSubModules.Remove(sub);

                            var funcList = currentFunctions.Select(o => o.ShallowCopy()).Where(a => !a.ValidTo.HasValue && a.SubModuleId.Equals(sub.Id)).ToList();
                            if (funcList.Any())
                                functionsToBeRemove.AddRange(funcList);
                        }
                        db.UpdateRange(subList);
                    }
                }
                db.UpdateRange(modulesToRemove);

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

            var freshSubModules = freshData.Select(a => new { a.ModuleName, a.SubModuleName, a.SubModuleShortName }).Distinct();

            var subModulesToRemove = currentSubModules.Select(o => o.ShallowCopy()).Where(a => !a.ValidTo.HasValue && !freshSubModules.Select(a => a.SubModuleName).Contains(a.Name)).ToList();
            if (subModulesToRemove.Any())
            {
                foreach (var sub in subModulesToRemove)
                {
                    sub.ValidTo = DateTime.Now;
                    currentSubModules.Remove(sub);

                    var funcList = currentFunctions.Select(o => o.ShallowCopy()).Where(a => !a.ValidTo.HasValue && a.SubModuleId.Equals(sub.Id)).ToList();
                    if (funcList.Any())
                        functionsToBeRemove.AddRange(funcList);
                }

                db.UpdateRange(subModulesToRemove);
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
            var freshFunctions = freshData.Select(a => new { a.SubModuleName, a.SubModuleShortName, a.FunctionName }).Distinct();

            var translates = await db.SystemTranslate.AsNoTracking().Where(a => a.Type == SystemTranslateTypes.NavigationMap).ToListAsync();
            var translatesToRemove = translates.Select(o => o.ShallowCopy()).Where(a => !freshFunctions.Select(a => a.FunctionName).Contains(a.Key)).ToList();
            var translatesToCreate = freshFunctions.Select(a => a.FunctionName).Where(a => !translates.Select(a => a.ShallowCopy()).Select(a => a.Key).Contains(a)).ToList();

            if (translatesToRemove.Any())
                db.RemoveRange(translatesToRemove);

            //var functionsToRemove = currentFunctions.Select(o => o.ShallowCopy()).Where(a => !a.ValidTo.HasValue && !freshFunctions.Select(a => a.FunctionName).Contains(a.Name)).ToList();
            //if (functionsToBeRemove.Any())
            //    functionsToRemove.AddRange(functionsToBeRemove);

            //if (functionsToRemove.Any())
            //{
            //    //removing navigation maps related to functions
            //    var navigationMaps = await db.NavigationMap.Where(a => a.FunctionId.HasValue && functionsToRemove.Select(b => b.Id).Contains(a.FunctionId.Value)).ToListAsync();
            //    if (navigationMaps.Any())
            //        db.RemoveRange(navigationMaps);

            //    //removing routes related to functions
            //    var routes = currentData.Where(a => a.FunctionId.HasValue && functionsToRemove.Select(b => b.Id).Contains(a.FunctionId.Value)).Select(o => o.ShallowCopy()).ToList();
            //    if (routes.Any())
            //    {
            //        foreach (var route in routes)
            //            currentData.Remove(route);

            //        db.RemoveRange(routes);
            //    }

            //    foreach (var func in functionsToRemove)
            //    {
            //        currentFunctions.Remove(func);
            //        func.ValidTo = DateTime.Now;
            //    }
            //    db.UpdateRange(functionsToRemove);

            //    await db.SaveChangesAsync();
            //}

            var functionsToCreate = freshFunctions.Where(a => !currentFunctions.Select(a => a.Name).Contains(a.FunctionName));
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

            if (translatesToRemove.Any())
            {
                db.RemoveRange(translatesToRemove);
                isChanged = true;
            }

            if (translatesToCreate.Any())
            {
                var languages = await db.SystemLanguage.AsNoTracking().Where(a => a.IsActive).ToListAsync();
                var translateList = new List<SystemTranslate>();
                foreach (var key in translatesToCreate)
                {
                    foreach (var lang in languages)
                    {
                        var translate = new SystemTranslate
                        {
                            LanguageId = lang.Id,
                            Key = key,
                            Type = SystemTranslateTypes.NavigationMap,
                            SystemType = SystemTranslateSystemTypes.NavigationMap
                        };
                        if (lang.Name.Equals("en-US"))
                            translate.Value = key;
                        translateList.Add(translate);
                    }
                }
                db.AddRange(translateList);
                isChanged = true;
            }
            #endregion

            foreach (var item in freshData)
            {
                long functionId = currentFunctions.Single(a => a.Name == item.FunctionName).Id;
                string modelName = string.Empty;

                #region SystemModel
                if (!string.IsNullOrWhiteSpace(item.ModelName))
                {
                    var modelInfo = currentSystemModels.Where(a => a.Name == item.ModelName).Select(a => new { a.Id, a.Name }).SingleOrDefault();
                    if (modelInfo is null)
                        return NotFound("Please Update System Models From /Development/UpdateModels");

                    if (!freshFunctionModels.Any(a => a.SystemFunctionId.Equals(functionId) && a.SystemModelId.Equals(modelInfo.Id)))
                        freshFunctionModels.Add(new SystemFunctionModel { SystemFunctionId = functionId, SystemModelId = modelInfo.Id });

                    modelName = modelInfo.Name;
                }
                #endregion


                if (currentData.Any(a => a.ActionName.Equals(item.ActionName) && a.DisplayName.Equals(item.DisplayName) && a.ControllerName.Equals(item.ControllerName) && a.Type.Equals(item.Type)))
                {
                    var currentItem = currentData.Single(a => a.ActionName.Equals(item.ActionName) && a.ControllerName.Equals(item.ControllerName) && a.DisplayName.Equals(item.DisplayName) && a.Type.Equals(item.Type));

                    if (!currentItem.FunctionId.HasValue)
                        currentItem.FunctionId = functionId;
                    else if (!currentItem.FunctionId.Value.Equals(functionId))
                        currentItem.FunctionId = functionId;

                    if (string.IsNullOrWhiteSpace(currentItem.ModelName) && !string.IsNullOrWhiteSpace(modelName))
                        currentItem.ModelName = modelName;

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
                        FunctionId = functionId,
                        ModelName = modelName
                    };

                    db.Add(itemToAdd);
                    isChanged = true;
                }

            }

            #region SystemModel
            foreach (var item in freshFunctionModels)
            {
                if (currentFunctionModels.Any(a => a.SystemFunctionId.Equals(item.SystemFunctionId) && a.SystemModelId.Equals(item.SystemModelId)))
                    currentFunctionModels.Remove(currentFunctionModels.Single(a => a.SystemFunctionId.Equals(item.SystemFunctionId) && a.SystemModelId.Equals(item.SystemModelId)));
                else
                {
                    db.Add(item);
                    isChanged = true;
                }
            }
            #endregion

            if (currentFunctionModels.Any())
            {
                db.RemoveRange(currentFunctionModels.AsEnumerable());
                isChanged = true;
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
                    await ReviewUserPermissions(currentModules.Where(a => !a.ValidTo.HasValue).ToList(), currentSubModules.Where(a => !a.ValidTo.HasValue).ToList(), currentFunctions.Where(a => !a.ValidTo.HasValue).ToList());
                }
                catch (Exception)
                {
                    //{ SystemSecurityRolePermission { Id: 10831} Added FK { FunctionId: < null >} FK { ModuleId: < null >} FK { ParentId: 10826} FK { RoleId: 9407c0c3 - 2ff4 - 42e9 - a579 - c877183ad250} FK { SubModuleId: 100} }
                    throw;
                }
            }


            if (!Request.Headers["Referer"].Any())
                return Ok("Done");
            else
                return Redirect(Request.Headers["Referer"].ToString());
        }

        private async Task ReviewUserPermissions(List<SystemModule> modules, List<SystemSubModule> subModules, List<SystemFunction> functions)
        {
            List<SystemSecurityUserPermission> newUserPermissions = new();
            var userPermissions = await db.SystemSecurityUserPermissions.Include(a => a.Types_UserPermissionId).ToListAsync();

            var userPermissionsToRemove = userPermissions.Where(a =>
            (a.FunctionId.HasValue && !functions.Select(b => b.Id).Contains(a.FunctionId.Value)) ||
            (a.SubModuleId.HasValue && !subModules.Select(b => b.Id).Contains(a.SubModuleId.Value)) ||
            (a.ModuleId.HasValue && !modules.Select(b => b.Id).Contains(a.ModuleId.Value))).ToList();

            foreach (var up in userPermissionsToRemove)
                userPermissions.Remove(up);

            List<SystemSecurityRolePermission> newRolePermissions = new();
            var rolePermissions = await db.SystemSecurityRolePermissions.Include(a => a.Types_RolePermissionId).ToListAsync();

            var rolePermissionsToRemove = rolePermissions.Where(a =>
            (a.FunctionId.HasValue && !functions.Select(b => b.Id).Contains(a.FunctionId.Value)) ||
            (a.SubModuleId.HasValue && !subModules.Select(b => b.Id).Contains(a.SubModuleId.Value)) ||
            (a.ModuleId.HasValue && !modules.Select(b => b.Id).Contains(a.ModuleId.Value))).ToList();

            foreach (var rp in rolePermissionsToRemove)
                rolePermissions.Remove(rp);

            var userIdList = await db.ApplicationUser.AsNoTracking().Select(a => a.Id).ToListAsync();

            foreach (var userId in userIdList)
            {
                foreach (var module in modules)
                {
                    if (!userPermissions.Any(a => a.UserId.Equals(userId) && a.ModuleId.HasValue && a.ModuleId.Equals(module.Id)))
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

                        newUserPermissions.Add(userPermission);
                    }
                }

                foreach (var subModule in subModules)
                {
                    if (!userPermissions.Any(a => a.UserId.Equals(userId) && a.SubModuleId.HasValue && a.SubModuleId.Value.Equals(subModule.Id)))
                    {
                        var userPermission = new SystemSecurityUserPermission
                        {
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

                        if (userPermissions.Any(a => a.UserId.Equals(userId) && a.ModuleId.HasValue && a.ModuleId.Value.Equals(subModule.ModuleId)))
                            userPermission.ParentId = userPermissions.Single(a => a.UserId.Equals(userId) && a.ModuleId.HasValue && a.ModuleId.Value.Equals(subModule.ModuleId)).Id;
                        else
                            userPermission.Parent = newUserPermissions.Single(a => a.UserId.Equals(userId) && a.ModuleId.HasValue && a.ModuleId.Value.Equals(subModule.ModuleId));

                        newUserPermissions.Add(userPermission);
                    }
                }

                foreach (var function in functions)
                {
                    if (!userPermissions.Any(a => a.UserId.Equals(userId) && a.FunctionId.HasValue && a.FunctionId.Value.Equals(function.Id)))
                    {
                        var userPermission = new SystemSecurityUserPermission
                        {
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

                        if (userPermissions.Any(a => a.UserId.Equals(userId) && a.SubModuleId.HasValue && a.SubModuleId.Value.Equals(function.SubModuleId)))
                            userPermission.ParentId = userPermissions.Single(a => a.UserId.Equals(userId) && a.SubModuleId.HasValue && a.SubModuleId.Value.Equals(function.SubModuleId)).Id;
                        else
                            userPermission.Parent = newUserPermissions.Single(a => a.UserId.Equals(userId) && a.SubModuleId.HasValue && a.SubModuleId.Value.Equals(function.SubModuleId));

                        newUserPermissions.Add(userPermission);
                    }
                }
            }

            var roleIdList = await db.ApplicationRole.AsTracking().Select(a => a.Id).ToListAsync();

            foreach (var roleId in roleIdList)
            {
                foreach (var module in modules)
                {
                    if (!rolePermissions.Any(a => a.RoleId.Equals(roleId) && a.ModuleId.HasValue && a.ModuleId.Equals(module.Id)))
                    {
                        var rolePermission = new SystemSecurityRolePermission
                        {
                            ParentId = null,
                            ModuleId = module.Id,
                            RoleId = roleId
                        };
                        rolePermission.Types_RolePermissionId = new List<SystemSecurityRolePermissionType>
                            {
                                new SystemSecurityRolePermissionType
                                {
                                    SystemSecurityRolePermission = rolePermission,
                                    Type = SystemPermissionTypes.NotSet
                                }
                            };

                        newRolePermissions.Add(rolePermission);
                    }
                }

                foreach (var subModule in subModules)
                {
                    if (!rolePermissions.Any(a => a.RoleId.Equals(roleId) && a.SubModuleId.HasValue && a.SubModuleId.Value.Equals(subModule.Id)))
                    {
                        var rolePermission = new SystemSecurityRolePermission
                        {
                            SubModuleId = subModule.Id,
                            RoleId = roleId
                        };
                        rolePermission.Types_RolePermissionId = new List<SystemSecurityRolePermissionType>
                            {
                                new SystemSecurityRolePermissionType
                                {
                                    SystemSecurityRolePermission = rolePermission,
                                    Type = SystemPermissionTypes.NotSet
                                }
                            };

                        if (rolePermissions.Any(a => a.RoleId.Equals(roleId) && a.ModuleId.HasValue && a.ModuleId.Value.Equals(subModule.ModuleId)))
                            rolePermission.ParentId = rolePermissions.Single(a => a.RoleId.Equals(roleId) && a.ModuleId.HasValue && a.ModuleId.Value.Equals(subModule.ModuleId)).Id;
                        else
                            rolePermission.Parent = newRolePermissions.Single(a => a.RoleId.Equals(roleId) && a.ModuleId.HasValue && a.ModuleId.Value.Equals(subModule.ModuleId));

                        newRolePermissions.Add(rolePermission);
                    }
                }

                foreach (var function in functions)
                {
                    if (!rolePermissions.Any(a => a.RoleId.Equals(roleId) && a.FunctionId.HasValue && a.FunctionId.Value.Equals(function.Id)))
                    {
                        var rolePermission = new SystemSecurityRolePermission
                        {
                            FunctionId = function.Id,
                            RoleId = roleId
                        };
                        rolePermission.Types_RolePermissionId = new List<SystemSecurityRolePermissionType>
                            {
                                new SystemSecurityRolePermissionType
                                {
                                    SystemSecurityRolePermission = rolePermission,
                                    Type = SystemPermissionTypes.NotSet
                                }
                            };

                        if (rolePermissions.Any(a => a.RoleId.Equals(roleId) && a.SubModuleId.HasValue && a.SubModuleId.Value.Equals(function.SubModuleId)))
                            rolePermission.ParentId = rolePermissions.Single(a => a.RoleId.Equals(roleId) && a.SubModuleId.HasValue && a.SubModuleId.Value.Equals(function.SubModuleId)).Id;
                        else
                            rolePermission.Parent = newRolePermissions.Single(a => a.RoleId.Equals(roleId) && a.SubModuleId.HasValue && a.SubModuleId.Value.Equals(function.SubModuleId));

                        newRolePermissions.Add(rolePermission);
                    }
                }
            }

            if (newUserPermissions.Any())
                db.AddRange(newUserPermissions);

            if (newRolePermissions.Any())
                db.AddRange(newRolePermissions);

            if (newUserPermissions.Any() || newRolePermissions.Any())
            {
                await db.SaveChangesAsync();
                await db.Database.ExecuteSqlRawAsync($"Update SystemSecurityUserPermissions Set TreeId = dbo.CreateSecurityUserPermissionTreeId(Id) where TreeId='/'");
            }
        }

        private async Task DeleteModelDataNotExistsAnyMore(List<ModelsOutput> freshData, List<SystemModel> currentData)
        {
            foreach (var currentD in currentData)
            {
                var freshD = freshData.Where(o => o.Name.Equals(currentD.Name));
                if (!freshD.Any())
                {
                    db.Remove(currentD);

                    //removing role permissions
                    var rolePermissions = await db.SystemSecurityRolePermissions.Include(a => a.Types_RolePermissionId)
                        .AsNoTracking().Where(a => a.ModelId.HasValue && a.ModelId.Value.Equals(currentD.Id)).ToListAsync();
                    foreach (var rolePerm in rolePermissions)
                    {
                        db.RemoveRange(rolePerm.Types_RolePermissionId);
                        db.Remove(rolePerm);
                    }

                    //removing user permissions
                    var userPermissions = await db.SystemSecurityUserPermissions.Include(a => a.Types_UserPermissionId)
                        .AsNoTracking().Where(a => a.ModelId.HasValue && a.ModelId.Value.Equals(currentD.Id)).ToListAsync();
                    foreach (var userPerm in userPermissions)
                    {
                        db.RemoveRange(userPerm.Types_UserPermissionId);
                        db.Remove(userPerm);
                    }
                }
                else
                    foreach (var prop in currentD.Properties_SystemModelId)
                        if (!freshD.Any(o => o.Properties.Any(p => p.Name == prop.Name)))
                        {
                            db.Remove(prop);

                            //removing role permissions
                            var rolePermissions = await db.SystemSecurityRolePermissions.Include(a => a.Types_RolePermissionId)
                                .AsNoTracking().Where(a => a.ModelPropertyId.HasValue && a.ModelPropertyId.Value.Equals(prop.Id)).ToListAsync();
                            foreach (var rolePerm in rolePermissions)
                            {
                                db.RemoveRange(rolePerm.Types_RolePermissionId);
                                db.Remove(rolePerm);
                            }

                            //removing user permissions
                            var userPermissions = await db.SystemSecurityUserPermissions.Include(a => a.Types_UserPermissionId)
                                .AsNoTracking().Where(a => a.ModelPropertyId.HasValue && a.ModelPropertyId.Value.Equals(prop.Id)).ToListAsync();
                            foreach (var userPerm in userPermissions)
                            {
                                db.RemoveRange(userPerm.Types_UserPermissionId);
                                db.Remove(userPerm);
                            }
                        }
            }
        }

        private void UpdateChangesAndAddNewModelData(List<ModelsOutput> freshData, List<SystemModel> currentData, out List<SystemModel> newModels, out List<SystemModelProperty> newModelPeroperties)
        {
            newModels = new();
            newModelPeroperties = new();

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

                    newModels.Add(itemToAdd);
                }

                foreach (var prop in item.Properties)
                    if (!prop.Name.Equals("RowVersion") && !prop.Name.Equals("RowId"))
                        if (!itemToAdd.Properties_SystemModelId.Any(o => o.Name == prop.Name))
                        {
                            if (!prop.Type.Equals("IFormFile") && !prop.Type.Contains("[]"))
                            {
                                var newProp = new SystemModelProperty
                                {
                                    Name = prop.Name,
                                    Type = prop.Type.Replace("?", ""),
                                    RelationType = prop.RelationType,
                                    SystemModelId = itemToAdd.Id
                                };
                                itemToAdd.Properties_SystemModelId.Add(newProp);

                                newModelPeroperties.Add(newProp);
                            }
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
            ReadModels.GetAll(_environment.ContentRootPath.Remove(_environment.ContentRootPath.Length - 4) + "\\MES.Application.Library\\Models");
            ReadModels.GetAll(_environment.ContentRootPath.Remove(_environment.ContentRootPath.Length - 4) + "\\MES.Infra.Data.MongoClient\\ViewModels");
            ReadModels.GetAll(_environment.ContentRootPath.Remove(_environment.ContentRootPath.Length - 4) + "\\_OtherProjectSource\\X.PagedList");
            ReadModels.GetAll(_environment.ContentRootPath.Remove(_environment.ContentRootPath.Length - 4) + "\\\\MES.Infra.Data.MongoClient\\SearchModels");


            freshData.AddRange(ReadModels.Outputs);


            freshData = freshData.Where(a => a.Properties.Any()).ToList();
            return freshData;
        }
    }
    #endregion
}
