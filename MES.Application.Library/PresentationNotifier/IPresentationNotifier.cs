using System.Collections.Generic;

namespace MES.Application.Library.PresentationNotifier
{
    public interface IPresentationNotifier
    {
        void RaiseError(string title, string message);
        void RaiseError(string title, string message, List<string> parameterValue);
        void RaiseSuccess(string title, string message);
        void RaiseSuccess(string title, string message, List<string> parameterValue);
        void RaiseNotification(string title, string message);
        List<PresentationNotifierModel> GetAll();
    }
}
