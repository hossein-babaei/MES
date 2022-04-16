using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemFunctionModel;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemFunctionModel
{
    public class CreateSystemFunctionModelHandler : IRequestHandler<CreateSystemFunctionModelCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemFunctionModelRepository _repository;

        public CreateSystemFunctionModelHandler(IMapper mapper, IPresentationNotifier notifier, ISystemFunctionModelRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemFunctionModelCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.System.SystemFunctionModel>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
