using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Hubs;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Localization;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Mvc.Helpers
{
    public class BaseController : Controller
    {
        protected IUnitOfWork _unitOfWork;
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

        public string MakeGlobalSearchReadOnlyCondition(List<ItemsModel> items)
        {
            var data = new ContainerNodeModel { Items = new List<ItemsModel>(), Containers = new List<ContainerNodeModel>() };

            if (items.Count > 1)
                data.Glue = "and";

            foreach (var item in items)
            {
                data.Items.Add(new ItemsModel
                {
                    Column = item.Column,
                    ColumnType = item.ColumnType,
                    ConditionType = "1",
                    Keyword = item.Keyword,
                    Operator = item.Operator,
                    RelationType = item.RelationType,
                    Status = item.Status
                });
            }

            return JsonConvert.SerializeObject(data);
        }

        public async Task SaveChanges()
        {
            try
            {
                await _unitOfWork.CommitAsync();

                var path = HttpContext.Request.Headers["Referer"].ToString();

                if (path.IndexOf('?') > -1)
                    path = path.Remove(path.IndexOf('?'));

                path = path.Replace($"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}", "");

                await _systemHub.Clients.Group(path).SendAsync("DataChangesMade");
            }
            catch (System.Exception ex)
            {
                throw new System.Exception(ex.Message, ex.InnerException);
            }
        }

        public async Task SaveChanges(string dataChangeKey)
        {
            try
            {
                await _unitOfWork.CommitAsync();

                await _systemHub.Clients.Group(dataChangeKey).SendAsync("DataChangesMadeInModal", _localizer["Changes to the data you were editing were applied by the server."].ToString());
            }
            catch (System.Exception ex)
            {
                throw new System.Exception(ex.Message, ex.InnerException);
            }
        }

        public async Task SaveChangesWhitoutDataChangesAlert()
        {
            try
            {
                await _unitOfWork.CommitAsync();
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

                if (presentationNotifierModel.ParameterValue is not null && presentationNotifierModel.ParameterValue.Any())
                    presentationNotifierModel.Description = string.Format(presentationNotifierModel.Description, presentationNotifierModel.ParameterValue);
            }
            return presentationNotifiers;
        }
    }
}
