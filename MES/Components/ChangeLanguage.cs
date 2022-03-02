using MES.Application.Interfaces.System;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace MES.Components
{
    public class ChangeLanguage : ViewComponent
    {
        private readonly ISystemLanguageService _systemLanguageService;

        public ChangeLanguage(ISystemLanguageService systemLanguageService)
        {
            _systemLanguageService = systemLanguageService;
        }

        /// <summary>
        /// Change language dropdown
        /// </summary>
        [ResponseCache(Duration = 1200)]
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View(await _systemLanguageService.SystemLanguageDropdown());
        }
    }
}
