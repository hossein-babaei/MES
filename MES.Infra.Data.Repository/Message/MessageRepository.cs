using MES.Application.Library.Enums;
using MES.Domain.Interfaces.Message;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.Message
{
    public class MessageRepository : Repository<Domain.Models.Message.Message>, IMessageRepository
    {
        public MessageRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, Domain.Models.Message.Message Message)
        {
           return true;
        }
    }
}
