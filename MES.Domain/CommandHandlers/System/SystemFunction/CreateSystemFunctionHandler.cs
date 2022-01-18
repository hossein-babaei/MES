using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemFunction;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemFunction
{
    public class CreateSystemFunctionHandler : IRequestHandler<CreateSystemFunctionCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemFunctionRepository _repository;

        public CreateSystemFunctionHandler(IMapper mapper, IPresentationNotifier notifier, ISystemFunctionRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemFunctionCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemFunction>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
