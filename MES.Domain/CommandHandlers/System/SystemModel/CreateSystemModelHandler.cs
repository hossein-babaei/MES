using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemModel;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemModel
{
    public class CreateSystemModelHandler : IRequestHandler<CreateSystemModelCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemModelRepository _repository;

        public CreateSystemModelHandler(IMapper mapper, IPresentationNotifier notifier, ISystemModelRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemModelCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemModel>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
