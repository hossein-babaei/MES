namespace MES.Domain.Commands.System.SystemCompanySmsTemplate
{
    public class DeleteSystemCompanySmsTemplateCommand : SystemCompanySmsTemplateCommand
    {
        public DeleteSystemCompanySmsTemplateCommand()
        {

        }

        public DeleteSystemCompanySmsTemplateCommand(long id)
        {
            Id = id;
        }
    }
}
