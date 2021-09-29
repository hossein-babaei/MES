using MES.Domain.Core.Events;
using System;

namespace MES.Domain.Core.Commands
{
    public abstract class PresentationNotifierCommand : PresentationNotifierMessage
    {
        public DateTime Timestamp { get; protected set; }

        protected PresentationNotifierCommand()
        {
            Timestamp = DateTime.Now;
        }
    }
}
