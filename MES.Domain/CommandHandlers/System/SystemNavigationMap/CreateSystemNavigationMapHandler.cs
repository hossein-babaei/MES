using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemNavigationMap;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemNavigationMap
{
    public class CreateSystemNavigationMapHandler : IRequestHandler<CreateSystemNavigationMapCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemNavigationMapRepository _repository;

        public CreateSystemNavigationMapHandler(IMapper mapper, IPresentationNotifier notifier, ISystemNavigationMapRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemNavigationMapCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemNavigationMap>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
