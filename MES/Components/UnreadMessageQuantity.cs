using MES.Domain.Models;
using MES.Infra.Data.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace MES.Components
{
    public class UnreadMessageQuantity : ViewComponent
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public UnreadMessageQuantity(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [Authorize]
        [ResponseCache(Duration = 60)]
        public async Task<IViewComponentResult> InvokeAsync()
        {
            ViewData["Quantity"] = await _context.MessageRecipient.AsNoTracking().CountAsync(a => !a.IsRead && a.UserId.Equals(_userManager.GetUserId(UserClaimsPrincipal)));
            return View();
        }
    }
}
