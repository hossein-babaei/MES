using MES.Domain.Core.Bus;
using MES.Domain.Core.Commands;
using MediatR;
using System.Collections.Generic;
using System.Threading.Tasks;
using MES.Application.Library.PresentationNotifier;
using System.Threading;

namespace MES.Infra.Bus
{

    public sealed class InMemoryBus : IMediatorHandler
    {
        private readonly IMediator _mediator;

        public InMemoryBus(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<List<PresentationNotifierModel>> SendCommand<T>(T command, CancellationToken cancellationToken) where T : Command
        {
            return await _mediator.Send(command, cancellationToken);
        }
    }

}
