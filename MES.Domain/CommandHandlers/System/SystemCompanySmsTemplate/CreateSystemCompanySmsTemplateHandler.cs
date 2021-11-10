using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemCompanySmsTemplate;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemCompanySmsTemplate
{
    public class CreateSystemCompanySmsTemplateHandler : IRequestHandler<CreateSystemCompanySmsTemplateCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemCompanySmsTemplateRepository _repository;

        public CreateSystemCompanySmsTemplateHandler(IMapper mapper, IPresentationNotifier notifier, ISystemCompanySmsTemplateRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemCompanySmsTemplateCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.System.SystemCompanySmsTemplate>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
