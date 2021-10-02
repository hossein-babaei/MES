using MES.Application.Library.Enums;

namespace MES.Application.Library.PresentationNotifier
{
    public class PresentationNotifierModel
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public ViewNotificationTypes Type { get; set; }
    }
}
