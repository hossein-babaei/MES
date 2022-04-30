using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Interfaces.Message;
using MES.Domain.Models.Message;
using MES.Infra.Data.Base;
using System.Collections.Generic;

namespace MES.Infra.Data.Repository.Message
{
    public class MessageGroupRepository : Repository<MessageGroup>, IMessageGroupRepository
    {
        public MessageGroupRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private List<PresentationNotifierModel> Validation(CommandType commandType, MessageGroup messageGroup)
        {
            return new List<PresentationNotifierModel>();
        }
    }
}
