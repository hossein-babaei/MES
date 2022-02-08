using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using MES.Domain.Base.Interfaces;
using MES.Infra.Data.MongoClient.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Serilog;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MES.Infra.Data.Base
{
    public class UnitOfWork : IUnitOfWork
    {
        private DbFactory _dbFactory;
        private readonly IMemoryCache _memoryCache;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UnitOfWork(DbFactory dbFactory, IMemoryCache memoryCache, IHttpContextAccessor httpContextAccessor)
        {
            _dbFactory = dbFactory;
            _memoryCache = memoryCache;
            _httpContextAccessor = httpContextAccessor;
        }

        public Task<int> CommitAsync()
        {
            var profiles = _memoryCache.Get<List<UserProfileModel>>(MemoryCacheIds.UserProfileList.ToString());
            var routes = _memoryCache.Get<List<SystemRouteWithFunctionModel>>(MemoryCacheIds.SecurityRouteWithFunction.ToString() + CultureInfo.CurrentCulture.Name);

            string userId = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            string userFullname = "Anonymous";
            var userProfile = profiles.SingleOrDefault(a => a.Id.Equals(userId));
            if (userProfile is not null)
                userFullname = userProfile.Firstname + " " + userProfile.Lastname;

            var pathArr = _httpContextAccessor.HttpContext.Request.Path.Value.Split("/", System.StringSplitOptions.RemoveEmptyEntries);

            string path = "";
            string action = "";
            string controller = "";
            if (pathArr.Length == 0)
            {
                path = "/Home/Index";
                action = "Index";
                controller = "Home";
            }
            else if (pathArr.Length == 1)
            {
                path = $"/{pathArr[0]}/Index";
                action = "Index";
                controller = pathArr[0];
            }
            else
            {
                path = $"/{pathArr[0]}/{pathArr[1]}";
                action = pathArr[1];
                controller = pathArr[0];
            }

            var route = routes.FirstOrDefault(a => a.ActionName is not null && a.ControllerName is not null && a.ActionName.Equals(action) && a.ControllerName.Equals(controller));

            // _dbFactory.DbContext.ChangeTracker.DetectChanges();
            foreach (var change in _dbFactory.DbContext.ChangeTracker.Entries())
            {
                var entityName = change.Entity.GetType().Name;

                if (change.State == EntityState.Modified)
                {
                    var values = new List<LogUpdateFormData>();
                    foreach (var prop in change.OriginalValues.Properties)
                    {
                        var originalValue = change.OriginalValues[prop]?.ToString();
                        var currentValue = change.CurrentValues[prop]?.ToString();

                        values.Add(new LogUpdateFormData(prop.PropertyInfo.Name, originalValue, currentValue, originalValue != currentValue));
                    }

                    if (route is null)
                        Log.ForContext("EventType", (int)SystemLogEventType.UpdateItem)
                            .ForContext("UpdateFormData", values, true)
                            .ForContext("UserId", userId)
                            .ForContext("UserFullname", userFullname)
                            .ForContext("Path", path)
                            .Information("{@EntityName} Has Been Updated.", entityName);
                    else
                        Log.ForContext("EventType", (int)SystemLogEventType.UpdateItem)
                            .ForContext("UpdateFormData", values, true)
                            .ForContext("UserId", userId)
                            .ForContext("UserFullname", userFullname)
                            .ForContext("Path", path)
                            .ForContext("FunctionId", route.FunctionId).ForContext("FunctionName", route.FunctionName)
                            .ForContext("SubModuleId", route.SubModuleId).ForContext("SubModuleName", route.SubModuleName)
                            .ForContext("ModuleId", route.ModuleId).ForContext("ModuleName", route.ModuleName)
                            .Information("{@EntityName} Has Been Updated.", entityName);
                }
                else if (change.State == EntityState.Added)
                {
                    var values = new List<LogCreateFormData>();
                    foreach (var prop in change.CurrentValues.Properties)
                        values.Add(new LogCreateFormData(prop.PropertyInfo.Name, change.CurrentValues[prop]?.ToString()));

                    if (route is null)
                        Log.ForContext("EventType", (int)SystemLogEventType.AddItem)
                            .ForContext("CreateFormData", values, true)
                            .ForContext("UserId", userId)
                            .ForContext("UserFullname", userFullname)
                            .ForContext("Path", path)
                            .Information("{@EntityName} Has Been Created.", entityName);
                    else
                        Log.ForContext("EventType", (int)SystemLogEventType.AddItem)
                            .ForContext("CreateFormData", values, true)
                            .ForContext("UserId", userId)
                            .ForContext("UserFullname", userFullname)
                            .ForContext("Path", path)
                            .ForContext("FunctionId", route.FunctionId).ForContext("FunctionName", route.FunctionName)
                            .ForContext("SubModuleId", route.SubModuleId).ForContext("SubModuleName", route.SubModuleName)
                            .ForContext("ModuleId", route.ModuleId).ForContext("ModuleName", route.ModuleName)
                            .Information("{@EntityName} Has Been Created.", entityName);
                }
                else if (change.State == EntityState.Deleted)
                {
                    var values = new List<LogDeleteFormData>();
                    foreach (var prop in change.CurrentValues.Properties)
                        values.Add(new LogDeleteFormData(prop.PropertyInfo.Name, change.CurrentValues[prop]?.ToString()));

                    if (route is null)
                        Log.ForContext("EventType", (int)SystemLogEventType.DeleteItem)
                            .ForContext("DeleteFormData", values, true)
                            .ForContext("UserId", userId)
                            .ForContext("UserFullname", userFullname)
                            .ForContext("Path", path)
                            .Information("{@EntityName} Has Been Deleted.", entityName);
                    else
                        Log.ForContext("EventType", (int)SystemLogEventType.DeleteItem)
                            .ForContext("DeleteFormData", values, true)
                            .ForContext("UserId", userId)
                            .ForContext("UserFullname", userFullname)
                            .ForContext("Path", path)
                            .ForContext("FunctionId", route.FunctionId).ForContext("FunctionName", route.FunctionName)
                            .ForContext("SubModuleId", route.SubModuleId).ForContext("SubModuleName", route.SubModuleName)
                            .ForContext("ModuleId", route.ModuleId).ForContext("ModuleName", route.ModuleName)
                            .Information("{@EntityName} Has Been Deleted.", entityName);
                }
            }

            return _dbFactory.DbContext.SaveChangesAsync();
        }
    }
}
