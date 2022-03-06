using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageUsersStatus;
using MES.Domain.Models.Message;

namespace MES.Application.Interfaces.Message
{
    public interface IMessageUsersStatusService : IService<MessageUsersStatus, MessageUsersStatusViewModel, CreateMessageUsersStatusCommand, EditMessageUsersStatusCommand, DeleteMessageUsersStatusCommand>
    {
    }
}
