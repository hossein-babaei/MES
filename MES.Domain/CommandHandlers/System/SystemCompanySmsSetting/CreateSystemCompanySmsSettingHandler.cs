using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemCompanySmsSetting;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemCompanySmsSetting
{
    public class CreateSystemCompanySmsSettingHandler : IRequestHandler<CreateSystemCompanySmsSettingCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemCompanySmsSettingRepository _repository;

        public CreateSystemCompanySmsSettingHandler(IMapper mapper, IPresentationNotifier notifier, ISystemCompanySmsSettingRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemCompanySmsSettingCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.System.SystemCompanySmsSetting>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
