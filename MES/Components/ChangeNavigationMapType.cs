using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using MES.Application.ViewModels.System;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;

namespace MES.Components
{
    public class ChangeNavigationMapType : ViewComponent
    {
        private readonly IMapper _autoMapper;
        private readonly IMemoryCache _memoryCache;

        public ChangeNavigationMapType(IMapper autoMapper, IMemoryCache memoryCache)
        {
            _autoMapper = autoMapper;
            _memoryCache = memoryCache;
        }

        /// <summary>
        /// Change navigation map type dropdown
        /// </summary>
        [ResponseCache(Duration = 1200)]
        public IViewComponentResult Invoke()
        {
            var types = _memoryCache.Get<List<SystemNavigationMapTypeViewModel>>(MemoryCacheIds.NavigationMapTypes.ToString());
            var data = types.AsQueryable().ProjectTo<ChangeNavigationMapDropDownViewModel>(_autoMapper.ConfigurationProvider).ToList();

            if (User.Identity.IsAuthenticated)
            {
                var userProfile = _memoryCache.Get<UserProfileModel>($"{MemoryCacheIds.UserProfile}-{HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)}");
                if (string.IsNullOrWhiteSpace(userProfile.NavigationMapTypeRowId))
                    data.Single(a => a.IsSystemic).Selected = true;
                else
                {
                    var item = data.SingleOrDefault(a => a.RowId.Equals(userProfile.NavigationMapTypeRowId));
                    if (item == null)
                        data.Single(a => a.IsSystemic).Selected = true;
                    else
                        item.Selected = true;
                }
            }
            else
                data.Single(a => a.IsSystemic).Selected = true;

            return View(data);
        }
    }
}
