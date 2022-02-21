using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemNavigationMapType;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemNavigationMapType
{
    public class CreateSystemNavigationMapTypeHandler : IRequestHandler<CreateSystemNavigationMapTypeCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemNavigationMapTypeRepository _repository;

        public CreateSystemNavigationMapTypeHandler(IMapper mapper, IPresentationNotifier notifier, ISystemNavigationMapTypeRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemNavigationMapTypeCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemNavigationMapType>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
