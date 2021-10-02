using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemHelp;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemHelp
{
    public class CreateSystemHelpHandler : IRequestHandler<CreateSystemHelpCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemHelpRepository _repository;

        public CreateSystemHelpHandler(IMapper mapper, IPresentationNotifier notifier, ISystemHelpRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemHelpCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemHelp>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
