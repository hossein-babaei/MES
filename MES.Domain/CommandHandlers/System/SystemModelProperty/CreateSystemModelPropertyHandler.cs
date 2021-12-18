using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemModelProperty;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemModelProperty
{
    public class CreateSystemModelPropertyHandler : IRequestHandler<CreateSystemModelPropertyCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemModelPropertyRepository _repository;

        public CreateSystemModelPropertyHandler(IMapper mapper, IPresentationNotifier notifier, ISystemModelPropertyRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemModelPropertyCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemModelProperty>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
