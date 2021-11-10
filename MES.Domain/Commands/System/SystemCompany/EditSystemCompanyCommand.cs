namespace MES.Domain.Commands.System.SystemCompany
{
    public class EditSystemCompanyCommand : SystemCompanyCommand
    {
        public EditSystemCompanyCommand()
        {

        }

        public EditSystemCompanyCommand(long id, string name, long languageId)
        {
            Id = id;
            Name = name;
            LanguageId = languageId;
        }
    }
}
