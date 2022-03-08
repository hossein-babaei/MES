using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Collections.Generic;
using System.Globalization;

namespace MES.Mvc.Helpers
{
    public class BaseController : Controller
    {
        protected IStringLocalizer<MessageResource> _localizer;
        protected readonly string culture = CultureInfo.CurrentCulture.Name;
        protected readonly int _memoryCacheTimeout = 120;

        public PresentationNotifierModel SuccessMessage()
        {
            return new PresentationNotifierModel
            {
                Description = _localizer[Application.Library.Messages.SuccessMessage.OperationSuccess],
                Title = _localizer["Success"],
                Type = ViewNotificationTypes.success
            };
        }

        public PresentationNotifierModel SuccessMessage(string functionName)
        {
            return new PresentationNotifierModel
            {
                Description = string.Format(_localizer[Application.Library.Messages.SuccessMessage.FunctionSuccess], _localizer[functionName]),
                Title = _localizer["Success"],
                Type = ViewNotificationTypes.success
            };
        }

        public PresentationNotifierModel ExceptionMessage(string message)
        {
            return new PresentationNotifierModel
            {
                Description = _localizer[message],
                Title = _localizer["Exception"],
                Type = ViewNotificationTypes.error
            };
        }

        public List<PresentationNotifierModel> TranslateMessage(List<PresentationNotifierModel> presentationNotifiers)
        {
            foreach (var presentationNotifierModel in presentationNotifiers)
            {
                presentationNotifierModel.Description = _localizer[presentationNotifierModel.Description];
                presentationNotifierModel.Title= _localizer[presentationNotifierModel.Title];
            }
            return presentationNotifiers;
        }
    }
}
