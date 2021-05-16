using MES.Data;
using MES.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Components
{
    public class NavigationMap : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public NavigationMap(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Creates navigation map in sidebar
        /// </summary>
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

            return View(await _context.NavigationMap.Include(a => a.SystemFunction).Where(a => a.TypeId.Equals(navigationMapTypeId) && a.TreeId.GetLevel() <= 4).Select(a => new NavigationMapVM
            {
                Id = a.Id,
                RowId = a.RowId,
                Icon = a.Icon,
                IsChild = a.IsChild,
                ParentId = a.ParentId,
                Sequence = a.Sequence,
                Title = a.Title,
                Type = a.Type,
                Url = a.Type.Equals((byte)NavigationMapTypes.Function) ? a.SystemFunction.Url : a.Url
            }).ToListAsync());
        }
    }
}
