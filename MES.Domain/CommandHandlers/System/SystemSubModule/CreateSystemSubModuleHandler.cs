using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSubModule;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemSubModule
{
    public class CreateSystemSubModuleHandler : IRequestHandler<CreateSystemSubModuleCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSubModuleRepository _repository;

        public CreateSystemSubModuleHandler(IMapper mapper, IPresentationNotifier notifier, ISystemSubModuleRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemSubModuleCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemSubModule>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
