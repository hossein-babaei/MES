using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemModule;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemModule
{
    public class CreateSystemModuleHandler : IRequestHandler<CreateSystemModuleCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemModuleRepository _repository;

        public CreateSystemModuleHandler(IMapper mapper, IPresentationNotifier notifier, ISystemModuleRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemModuleCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemModule>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
