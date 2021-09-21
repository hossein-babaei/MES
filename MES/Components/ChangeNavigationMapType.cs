using MES.Infra.Data.Context;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Components
{
    public class ChangeNavigationMapType : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public ChangeNavigationMapType(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Change navigation map type dropdown
        /// </summary>
        [ResponseCache(Duration = 1200)]
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View(await _context.NavigationMapType.AsNoTracking().Select(a => new ChangeNavigationMapDropDownVM 
            {
                RowId = a.RowId,
                Title = a.Title,
                IsSystemic = a.IsSystemic
            }).OrderBy(a => a.Title).ToListAsync());
        }
    }
}
