using MES.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MES.Application.Web.Interfaces;

namespace MES.Application.Web.Services
{
    public class UserProfileService : IUserProfileService
    {
        private readonly HttpContext _httpContext;
        private readonly UserManager<ApplicationUser> _userManager;


        public UserProfileService(IHttpContextAccessor httpContextAccessor, UserManager<ApplicationUser> userManager)
        {
            _httpContext = httpContextAccessor.HttpContext;
            _userManager = userManager;
        }

        public string GetUserId() => _userManager.GetUserId(_httpContext.User);
        public string GetUserName() => _userManager.GetUserName(_httpContext.User);
        public async Task<string> GetUserPhoneNumber()
        {
            var currentUser = _userManager.Users.Where(o => o.UserName == GetUserName()).First();
            return await _userManager.GetPhoneNumberAsync(currentUser);
        }
    }
}
