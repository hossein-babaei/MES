using MES.Application.Interfaces.System;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Threading.Tasks;

namespace MES.Mvc.Components
{
    public class AuthenticationSlideshow : ViewComponent
    {
        private readonly ISystemLoginSliderService _service;
        private readonly ISystemLanguageService _languageService;

        public AuthenticationSlideshow(ISystemLoginSliderService service, ISystemLanguageService languageService)
        {
            _service = service;
            _languageService = languageService;
        }

        [ResponseCache(Duration = 1200)]
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var languageId = await _languageService.GetLanguageIdByCultureName(CultureInfo.CurrentCulture.Name);
            return View(await _service.GetByLanguageId(languageId.Value));
        }
    }
}
