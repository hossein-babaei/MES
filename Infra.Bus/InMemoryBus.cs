using MES.Domain.Core.Bus;
using MES.Domain.Core.Commands;
using MediatR;
using System.Collections.Generic;
using System.Threading.Tasks;
using MES.Application.Library.PresentationNotifier;

namespace MES.Infra.Bus
{

    public sealed class InMemoryBus : IMediatorHandler
    {
        private readonly IMediator _mediator;

        public InMemoryBus(IMediator mediator)
        {
            _mediator = mediator;
        }

        public Task<bool> SendCommand<T>(T command) where T : Command
        {
            return _mediator.Send(command);
        }

        public Task<List<PresentationNotifierModel>> SendNotifierCommand<T>(T command) where T : PresentationNotifierCommand
        {
            return _mediator.Send(command);
        }
    }

}
