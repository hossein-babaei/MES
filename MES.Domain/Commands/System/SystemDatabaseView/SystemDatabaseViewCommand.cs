using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemDatabaseView
{
    public class SystemDatabaseViewCommand : Command
    {
        public long Id { get; set; }
        public string ViewName { get; set; }
        public string ViewCommand { get; set; }
        public SystemDatabaseViewType ViewType { get; set; }
    }
}
