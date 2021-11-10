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
    public class DeleteSystemCompanySmsTemplateHandler : IRequestHandler<DeleteSystemCompanySmsTemplateCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemCompanySmsTemplateRepository _repository;

        public DeleteSystemCompanySmsTemplateHandler(IPresentationNotifier notifier, ISystemCompanySmsTemplateRepository repository)
        {
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(DeleteSystemCompanySmsTemplateCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Delete(item);

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
