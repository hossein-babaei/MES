using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSearchModelProperty;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemSearchModelProperty
{
    public class CreateSystemSearchModelPropertyHandler : IRequestHandler<CreateSystemSearchModelPropertyCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSearchModelPropertyRepository _repository;

        public CreateSystemSearchModelPropertyHandler(IMapper mapper, IPresentationNotifier notifier, ISystemSearchModelPropertyRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemSearchModelPropertyCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.System.SystemSearchModelProperty>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
