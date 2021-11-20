using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemRoute;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemRoute
{
    public class CreateSystemRouteHandler : IRequestHandler<CreateSystemRouteCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemRouteRepository _repository;

        public CreateSystemRouteHandler(IMapper mapper, IPresentationNotifier notifier, ISystemRouteRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemRouteCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemRoute>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
