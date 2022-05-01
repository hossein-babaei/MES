using MES.Application.Library.Enums;
using System.Collections.Generic;

namespace MES.Application.Library.PresentationNotifier
{
    public class PresentationNotifierModel
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public List<string> ParameterValue { get; set; }
        public string Description { get; set; }
        public ViewNotificationTypes Type { get; set; }
    }
}
