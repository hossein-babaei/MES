using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemCompanyMailSetting;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemCompanyMailSetting
{
    public class CreateSystemCompanyMailSettingHandler : IRequestHandler<CreateSystemCompanyMailSettingCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemCompanyMailSettingRepository _repository;

        public CreateSystemCompanyMailSettingHandler(IMapper mapper, IPresentationNotifier notifier, ISystemCompanyMailSettingRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemCompanyMailSettingCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.System.SystemCompanyMailSetting>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
