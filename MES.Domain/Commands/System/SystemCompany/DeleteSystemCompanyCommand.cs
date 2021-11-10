namespace MES.Domain.Commands.System.SystemCompany
{
    public class DeleteSystemCompanyCommand : SystemCompanyCommand
    {
        public DeleteSystemCompanyCommand()
        {

        }

        public DeleteSystemCompanyCommand(long id)
        {
            Id = id;
        }
    }
}
