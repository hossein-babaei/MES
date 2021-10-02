using AutoMapper;
using MediatR;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Interfaces.System;
using System.Threading;
using System.Threading.Tasks;
using MES.Application.Library.PresentationNotifier;
using System.Collections.Generic;

namespace MES.Domain.CommandHandlers.System.SystemTranslate
{
    public class CreateSystemTranslateHandler : IRequestHandler<CreateSystemTranslateCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemTranslateRepository _repository;

        public CreateSystemTranslateHandler(IMapper mapper, IPresentationNotifier notifier, ISystemTranslateRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemTranslateCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemTranslate>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
