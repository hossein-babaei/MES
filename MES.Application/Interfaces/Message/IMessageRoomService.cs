using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageRoom;
using MES.Domain.Models.Message;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.Message
{
    public interface IMessageRoomService : IService<MessageRoom, MessageRoomViewModel, CreateMessageRoomCommand, EditMessageRoomCommand, DeleteMessageRoomCommand>
    {
        public Task<List<MessageDropdownContentViewModel>> MessageDropdownContent(string userId);
    }
}
