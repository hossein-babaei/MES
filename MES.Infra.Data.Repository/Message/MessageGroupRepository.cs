using MES.Application.Library.Enums;
using MES.Domain.Interfaces.Message;
using MES.Domain.Models.Message;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.Message
{
    public class MessageGroupRepository : Repository<MessageGroup>, IMessageGroupRepository
    {
        public MessageGroupRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, MessageGroup MessageGroup)
        {
           return true;
        }
    }
}
