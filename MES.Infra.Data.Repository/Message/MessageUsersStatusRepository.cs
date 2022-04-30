using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Interfaces.Message;
using MES.Domain.Models.Message;
using MES.Infra.Data.Base;
using System.Collections.Generic;

namespace MES.Infra.Data.Repository.Message
{
    public class MessageUsersStatusRepository : Repository<MessageUsersStatus>, IMessageUsersStatusRepository
    {
        public MessageUsersStatusRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private List<PresentationNotifierModel> Validation(CommandType commandType, MessageUsersStatus MessageUsersStatus)
        {
          return new List<PresentationNotifierModel>();
        }
    }
}
