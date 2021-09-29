using MediatR;
using MES.Application.Library.PresentationNotifier;
using System.Collections.Generic;

namespace MES.Domain.Core.Events
{
    public abstract class PresentationNotifierMessage : IRequest<List<PresentationNotifierModel>>
    {
        public string MessageType { get; protected set; }

        protected PresentationNotifierMessage()
        {
            MessageType = GetType().Name;
        }
    }
}
