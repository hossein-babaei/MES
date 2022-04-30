using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Interfaces.Message;
using MES.Domain.Models.Message;
using MES.Infra.Data.Base;
using System.Collections.Generic;

namespace MES.Infra.Data.Repository.Message
{
    public class MessageRecipientRepository : Repository<MessageRecipient>, IMessageRecipientRepository
    {
        public MessageRecipientRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private List<PresentationNotifierModel> Validation(CommandType commandType, MessageRecipient messageRecipient)
        {
          return new List<PresentationNotifierModel>();
        }
    }
}
