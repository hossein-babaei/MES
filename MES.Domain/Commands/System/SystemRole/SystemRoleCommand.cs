using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemRole
{
    public class SystemRoleCommand : Command
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }
}
