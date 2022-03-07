using MES.Domain.Core.Events;
using System;

namespace MES.Domain.Core.Commands
{
    public class SaveChatMessageCommand : SaveChatMessageEvent
    {
        public DateTime Timestamp { get; protected set; }

        protected SaveChatMessageCommand()
        {
            Timestamp = DateTime.Now;
        }
    }
}
