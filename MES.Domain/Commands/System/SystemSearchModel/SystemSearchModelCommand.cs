using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemSearchModel
{
    public class SystemSearchModelCommand : Command
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public string Namespace { get; set; }
        public string SearchPath { get; set; }
        public string AutoCompletePath { get; set; }
        public string DefaultSelectedProperty { get; set; }
        public string RelatedDomainModelName { get; set; }
    }
}
