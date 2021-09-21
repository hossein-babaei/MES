using MES.Infra.Data.Context;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Components
{
    public class ChangeLanguage : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public ChangeLanguage(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Change language dropdown
        /// </summary>
        [ResponseCache(Duration = 1200)]
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View(await _context.SystemLanguage.AsNoTracking().Where(a => a.IsActive).Select(a => new ChangeLanguageDropDownVM
            {
                Name = a.Name,
                NativeName = a.NativeName,
                RegionName = a.RegionShortName
            }).OrderBy(a => a.Name).ToListAsync());
        }
    }
}
