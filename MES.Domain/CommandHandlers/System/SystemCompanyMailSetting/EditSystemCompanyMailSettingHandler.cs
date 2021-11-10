using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemCompanyMailSetting;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemCompanyMailSetting
{
    public class EditSystemCompanyMailSettingHandler : IRequestHandler<EditSystemCompanyMailSettingCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemCompanyMailSettingRepository _repository;

        public EditSystemCompanyMailSettingHandler(IMapper mapper, IPresentationNotifier notifier, ISystemCompanyMailSettingRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemCompanyMailSettingCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.System.SystemCompanyMailSetting)_mapper.Map(request, item, typeof(EditSystemCompanyMailSettingCommand), typeof(Models.System.SystemCompanyMailSetting)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
