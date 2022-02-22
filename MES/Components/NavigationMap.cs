using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using MES.Application.Web.Security.Models;
using MES.Application.ViewModels.System;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace MES.Components
{
    public class NavigationMap : ViewComponent
    {
        private readonly IMemoryCache _memoryCache;

        public NavigationMap(IMemoryCache memoryCache)
        {
            _memoryCache = memoryCache;
        }

        /// <summary>
        /// Creates navigation map in sidebar
        /// </summary>
        /// 
        [Authorize]
        [ResponseCache(Duration = 1200)]
        public IViewComponentResult Invoke()
        {
            string navigationMapTypeRowId = "";
            var navigationMapTypes = _memoryCache.Get<List<SystemNavigationMapTypeViewModel>>(MemoryCacheIds.NavigationMapTypes.ToString());
            var userProfile = _memoryCache.Get<UserProfileModel>($"{MemoryCacheIds.UserProfile}-{HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)}");

            if (string.IsNullOrWhiteSpace(userProfile.NavigationMapTypeRowId))
                navigationMapTypeRowId = navigationMapTypes.FirstOrDefault(a => a.IsSystemic).RowId;
            else
                navigationMapTypeRowId = userProfile.NavigationMapTypeRowId;

            var navigationMapTypeId = navigationMapTypes.Single(a => a.RowId.Equals(navigationMapTypeRowId)).Id;

            var navigationMap = _memoryCache.Get<List<SidebarNavigationMapViewModel>>($"{MemoryCacheIds.NavigationMap}-{User.Identity.Name}-{navigationMapTypeId}");

            return View(navigationMap);
        }
    }
}
