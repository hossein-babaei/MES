using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemCompany
{
    public class SystemCompanyCommand : Command
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public long LanguageId { get; set; }
    }
}
