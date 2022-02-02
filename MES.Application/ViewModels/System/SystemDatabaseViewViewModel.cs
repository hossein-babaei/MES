using MES.Application.Library.Enums;

namespace MES.Application.ViewModels.System
{
    public class SystemDatabaseViewViewModel
    {
        public long Id { get; set; }
        public string ViewName { get; set; }
        public string ViewCommand { get; set; }
        public SystemDatabaseViewType ViewType { get; set; }
        public string RowId { get; set; }
    }
}
