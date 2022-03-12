using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemNavigationMap.Custom
{
    public class DeleteSystemNavigationMapCustomCommand : Command
    {
        public long Id { get; set; }
    }
}
