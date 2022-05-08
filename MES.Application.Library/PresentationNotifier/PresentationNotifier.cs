using MES.Application.Library.Enums;
using System.Collections.Generic;

namespace MES.Application.Library.PresentationNotifier
{
    public class PresentationNotifier : IPresentationNotifier
    {
        private List<PresentationNotifierModel> _notificationList = new();

        public List<PresentationNotifierModel> GetAll() => _notificationList;

        public void RaiseError(string title, string message, List<string> parameterValue)
        {
            _notificationList.Add(new PresentationNotifierModel { Title = title, Description = message, Type = ViewNotificationTypes.error, ParameterValue = parameterValue });
        }

        public void RaiseError(string title, string message)
        {
            _notificationList.Add(new PresentationNotifierModel { Title = title, Description = message, Type = ViewNotificationTypes.error, ParameterValue = new List<string>() });
        }

        public void RaiseNotification(string title, string message)
        {
            _notificationList.Add(new PresentationNotifierModel { Title = title, Description = message, Type = ViewNotificationTypes.notification });
        }

        public void RaiseSuccess(string title, string message, List<string> parameterValue)
        {
            _notificationList.Add(new PresentationNotifierModel { Title = title, Description = message, Type = ViewNotificationTypes.success, ParameterValue = parameterValue });
        }

        public void RaiseSuccess(string title, string message)
        {
            _notificationList.Add(new PresentationNotifierModel { Title = title, Description = message, Type = ViewNotificationTypes.success, ParameterValue = new List<string>() });
        }
    }
}
