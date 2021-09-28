using MediatR;
using MES.Application.Library.PresentationNotifier;
using System;
using System.Collections.Generic;
using System.Text;

namespace MES.Domain.Core.Events
{
    public abstract class Message : IRequest<List<PresentationNotifierModel>>
    {
        public string MessageType { get; protected set; }

        protected Message()
        {
            MessageType = GetType().Name;
        }
    }
}
