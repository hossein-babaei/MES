using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageRoomUser;
using MES.Domain.Models.Message;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.Message
{
    public interface IMessageRoomUserService : IService<MessageRoomUser, MessageRoomUserViewModel, CreateMessageRoomUserCommand, EditMessageRoomUserCommand, DeleteMessageRoomUserCommand>
    {
        public Task<List<PresentationNotifierModel>> CreateMessageRoomUserWithRowId(CreateMessageGroupRequestViewModel request);
        public Task<List<PresentationNotifierModel>> UpdateMessageRoomUserByValidTo(string rowId);
    }
}
