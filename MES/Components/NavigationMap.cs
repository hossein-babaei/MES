using MES.Application.Library.Enums;
using MES.Application.ViewModels.System;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Generic;
using System.Linq;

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

            HttpContext.Request.Cookies.TryGetValue("NavigationMapType", out string cookieVal);

            var navigationMapTypes = _memoryCache.Get<List<SystemNavigationMapTypeViewModel>>(MemoryCacheIds.NavigationMapTypes.ToString());
            if (string.IsNullOrEmpty(cookieVal))
                navigationMapTypeRowId = navigationMapTypes.FirstOrDefault(a => a.IsSystemic).RowId;
            else
                navigationMapTypeRowId = cookieVal;

            var navigationMapTypeId = navigationMapTypes.Single(a => a.RowId.Equals(navigationMapTypeRowId)).Id;


            var navigationMap = _memoryCache.Get<List<NavigationMapVM>>($"{MemoryCacheIds.NavigationMap}-{User.Identity.Name}-{navigationMapTypeId}");

            return View(navigationMap);
        }
    }
}
