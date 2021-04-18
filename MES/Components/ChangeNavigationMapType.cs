using MES.Data;
using MES.Models;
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
                Id = a.Id,
                Title = a.Title
            }).OrderBy(a => a.Title).ToListAsync());
        }
    }
}
