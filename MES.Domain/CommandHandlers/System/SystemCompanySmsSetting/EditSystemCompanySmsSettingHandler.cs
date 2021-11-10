using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemCompanySmsSetting;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemCompanySmsSetting
{
    public class EditSystemCompanySmsSettingHandler : IRequestHandler<EditSystemCompanySmsSettingCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemCompanySmsSettingRepository _repository;

        public EditSystemCompanySmsSettingHandler(IMapper mapper, IPresentationNotifier notifier, ISystemCompanySmsSettingRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemCompanySmsSettingCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.System.SystemCompanySmsSetting)_mapper.Map(request, item, typeof(EditSystemCompanySmsSettingCommand), typeof(Models.System.SystemCompanySmsSetting)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
