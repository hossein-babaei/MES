using MES.Application.Library.PresentationNotifier;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Routing;
using MES.Application.Library.Extensions;
using MES.Application.Library.Models;
using MES.Application.Library.Enums;
using System.Reflection;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.Library.ModelValidator
{
    public class ModelStateValidator : IModelStateValidator
    {
        private readonly IMemoryCache _memoryCache;
        private readonly IPresentationNotifier _notifier;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ModelStateValidator(IMemoryCache memoryCache, IPresentationNotifier notifier, IHttpContextAccessor httpContextAccessor)
        {
            _memoryCache = memoryCache;
            _notifier = notifier;
            _httpContextAccessor = httpContextAccessor;
        }

        public List<PresentationNotifierModel> ValidateCreate<Model>(Model item) where Model : class
        {
            PropertyInfo[] props = typeof(Model).GetProperties();
            foreach (PropertyInfo prop in props)
            {
                object propValue = prop.GetValue(item);
                string propType = prop.PropertyType.Name.ToLower();

                foreach (var attribute in prop.GetCustomAttributes(true))
                {
                    if (attribute is RequiredAttribute)
                    {
                        var attr = (RequiredAttribute)attribute;

                        if (attr.AllowEmptyStrings && propType.Equals("string"))
                            continue;

                        if (propValue is null || (propType.Equals("string") && string.IsNullOrWhiteSpace(propValue.ToString())))
                        {
                            _notifier.RaiseError("Validation Error", attr.ErrorMessage);
                            break;
                        }
                    }
                    else if (attribute is StringLengthAttribute)
                    {
                        var attr = (StringLengthAttribute)attribute;

                        if (!attr.IsValid(propValue))
                        {
                            _notifier.RaiseError("Validation Error", attr.ErrorMessage);
                            break;
                        }
                    }
                }
            }

            var notifications = _notifier.GetAll();
            return notifications;
        }

        public List<PresentationNotifierModel> ValidateUpdate<Model>(Model item) where Model : class
        {
            var routeData = _httpContextAccessor.HttpContext.GetRouteData();
            string controller = routeData.GetControllerName();
            string action = routeData.GetActionName();

            dynamic postedData = (dynamic)item;

            object id;
            if (item.GetType().GetProperty("Id") == null)
                id = postedData.RowId;
            else
                id = postedData.Id;

            string userName = _httpContextAccessor.HttpContext.User.Identity.Name;

            // - getting permission tree to extract function
            var permissionTree = _memoryCache.Get<List<UserSecurityTreeModel>>($"{MemoryCacheIds.UserPermissionTree}-{userName}");
            var permissionTreeItem = permissionTree.Single(a => a.Controller == controller && a.Action == action && a.AccessType == SystemPermissionTypes.PostUpdate);
            // -

            // -- getting model and model properties permission
            var userPermissions = _memoryCache.Get<List<UserSecurityTreeModelModel>>($"{MemoryCacheIds.UserPermissionModels}-{userName}");
            var modelPermission = userPermissions.Where(a => a.ModelName.Equals(item.GetType().Name) && a.FunctionId.Equals(permissionTreeItem.FunctionId)).Single();
            // --

            var originalData = _memoryCache.Get<Model>($"{userName}-{item.GetType().Name}-{id}");

            PropertyInfo[] props = typeof(Model).GetProperties();
            foreach (PropertyInfo prop in props)
            {
                object propValue = prop.GetValue(item);
                string propType = prop.PropertyType.Name.ToLower();
                var propPermmission = modelPermission.UserSecurityTreeModelPropertyModels.SingleOrDefault(a => a.PropertyName.Equals(prop.Name));

                foreach (var attribute in prop.GetCustomAttributes(true))
                {
                    if (attribute is RequiredAttribute)
                    {
                        var attr = (RequiredAttribute)attribute;

                        if (attr.AllowEmptyStrings && propType.Equals("string"))
                            continue;

                        if (propValue is null || (propType.Equals("string") && string.IsNullOrWhiteSpace(propValue.ToString())))
                        {
                            _notifier.RaiseError("Validation Error", attr.ErrorMessage);
                            break;
                        }
                    }
                    else if (attribute is StringLengthAttribute)
                    {
                        var attr = (StringLengthAttribute)attribute;

                        if (!attr.IsValid(propValue))
                        {
                            _notifier.RaiseError("Validation Error", attr.ErrorMessage);
                            break;
                        }
                    }
                }

                if (propPermmission is null || propPermmission.AccessType == SystemPermissionTypes.Deny || propPermmission.AccessType == SystemPermissionTypes.Read)
                    prop.SetValue(item, typeof(Model).GetProperty(prop.Name).GetValue(originalData));
            }

            var notifications = _notifier.GetAll();
            return notifications;
        }
    }
}
