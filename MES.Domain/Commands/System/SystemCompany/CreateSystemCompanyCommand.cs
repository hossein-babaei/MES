namespace MES.Domain.Commands.System.SystemCompany
{
    public class CreateSystemCompanyCommand : SystemCompanyCommand
    {
        public CreateSystemCompanyCommand()
        {

        }

        public CreateSystemCompanyCommand(string name, long languageId)
        {
            Name = name;
            LanguageId = languageId;
        }
    }
}
