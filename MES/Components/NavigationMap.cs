using Helpers;
using MES.Domain.Models;
using MES.Infra.Data.Context;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Components
{
    public class NavigationMap : ViewComponent
    {
        private readonly IMemoryCache _memoryCache;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public NavigationMap(IMemoryCache memoryCache, ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _memoryCache = memoryCache;
            _context = context;
            _userManager = userManager;
        }

        /// <summary>
        /// Creates navigation map in sidebar
        /// </summary>
        /// 
        [Authorize]
        [ResponseCache(Duration = 1200)]
        public async Task<IViewComponentResult> InvokeAsync()
        {
            string navigationMapTypeRowId = "";

            HttpContext.Request.Cookies.TryGetValue("NavigationMapType", out string cookieVal);

            if (string.IsNullOrEmpty(cookieVal))
                navigationMapTypeRowId = await _context.NavigationMapType.AsNoTracking().Where(a => a.IsSystemic).Select(a => a.RowId).SingleAsync();
            else
                navigationMapTypeRowId = cookieVal;

            var navigationMapTypeId = await _context.NavigationMapType.AsNoTracking().Where(a => a.RowId.Equals(navigationMapTypeRowId)).Select(a => a.Id).SingleAsync();


            var navigationMap = _memoryCache.Get<List<NavigationMapVM>>($"NavigationMap-{navigationMapTypeId}");
            if (navigationMap == null)
            {
                await BuildSecurityTree.Build(_memoryCache, navigationMapTypeId, _context, _userManager.GetUserId(UserClaimsPrincipal));

                navigationMap = _memoryCache.Get<List<NavigationMapVM>>($"NavigationMap-{navigationMapTypeId}");
            }

            return View(navigationMap);
        }
    }
}
