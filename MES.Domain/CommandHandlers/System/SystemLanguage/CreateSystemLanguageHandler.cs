using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemLanguage;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemLanguage
{
    public class CreateSystemLanguageHandler : IRequestHandler<CreateSystemLanguageCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemLanguageRepository _repository;

        public CreateSystemLanguageHandler(IMapper mapper, IPresentationNotifier notifier, ISystemLanguageRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemLanguageCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemLanguage>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
