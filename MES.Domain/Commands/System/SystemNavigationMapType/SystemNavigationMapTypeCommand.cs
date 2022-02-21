using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemNavigationMapType
{
    public class SystemNavigationMapTypeCommand : Command
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public bool IsSystemic { get; set; }
    }
}
