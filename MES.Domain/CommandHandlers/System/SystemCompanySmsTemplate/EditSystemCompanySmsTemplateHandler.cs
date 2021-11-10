using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemCompanySmsTemplate;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemCompanySmsTemplate
{
    public class EditSystemCompanySmsTemplateHandler : IRequestHandler<EditSystemCompanySmsTemplateCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemCompanySmsTemplateRepository _repository;

        public EditSystemCompanySmsTemplateHandler(IMapper mapper, IPresentationNotifier notifier, ISystemCompanySmsTemplateRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemCompanySmsTemplateCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.System.SystemCompanySmsTemplate)_mapper.Map(request, item, typeof(EditSystemCompanySmsTemplateCommand), typeof(Models.System.SystemCompanySmsTemplate)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
