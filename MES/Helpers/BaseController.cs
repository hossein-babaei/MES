using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Hubs;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Localization;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;

namespace MES.Mvc.Helpers
{
    public class BaseController : Controller
    {
        private IUnitOfWork _unitOfWork;
        protected IHubContext<SystemHub> _systemHub;
        protected IStringLocalizer<MessageResource> _localizer;
        protected readonly string culture = CultureInfo.CurrentCulture.Name;
        protected readonly int _memoryCacheTimeout = 120;


        public BaseController(IUnitOfWork unitOfWork, IHubContext<SystemHub> systemHub, IStringLocalizer<MessageResource> localizer)
        {
            _unitOfWork = unitOfWork;
            _systemHub = systemHub;
            _localizer = localizer;
        }

        public async Task SaveChanges()
        {
            try
            {
                await _unitOfWork.CommitAsync();

                await _systemHub.Clients.Group(HttpContext.Request.Query["path"]).SendAsync("DataChangesMade");
            }
            catch (System.Exception ex)
            {
                throw new System.Exception(ex.Message, ex.InnerException);
            }
        }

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
