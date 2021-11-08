using MES.Domain.Core.Commands;

namespace MES.Domain.Commands.System.SystemMail
{
    public class DeleteSystemMailCommand : Command
    {
        public long Id { get; set; }

        public DeleteSystemMailCommand()
        {

        }

        public DeleteSystemMailCommand(long id)
        {
            Id = id;
        }
    }
}
