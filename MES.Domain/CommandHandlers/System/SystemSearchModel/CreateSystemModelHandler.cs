using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSearchModel;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemSearchModel
{
    public class CreateSystemSearchModelHandler : IRequestHandler<CreateSystemSearchModelCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSearchModelRepository _repository;

        public CreateSystemSearchModelHandler(IMapper mapper, IPresentationNotifier notifier, ISystemSearchModelRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemSearchModelCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.System.SystemSearchModel>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
