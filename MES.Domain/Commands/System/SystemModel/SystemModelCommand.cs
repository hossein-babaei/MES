using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemModel
{
    public class SystemModelCommand : Command
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public string Namespace { get; set; }
        public bool IsSystemic { get; set; }
        public string DefaultSelectedProperty { get; set; }
    }
}
