using MediatR;
using MES.Application.Library.Models;

namespace MES.Domain.Core.Events
{
    public abstract class SaveChatMessageEvent : IRequest<SaveChatMessageOutputModel>
    {
        public string MessageType { get; protected set; }

        protected SaveChatMessageEvent()
        {
            MessageType = GetType().Name;
        }
    }
}
