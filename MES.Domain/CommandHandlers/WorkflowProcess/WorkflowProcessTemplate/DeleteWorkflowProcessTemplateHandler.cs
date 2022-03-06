using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.WorkflowProcess.WorkflowProcessTemplate;
using MES.Domain.Interfaces.WorkflowProcess;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.WorkflowProcess.WorkflowProcessTemplate
{
    public class DeleteWorkflowProcessTemplateHandler : IRequestHandler<DeleteWorkflowProcessTemplateCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowProcessTemplateRepository _repository;

        public DeleteWorkflowProcessTemplateHandler(IPresentationNotifier notifier, IWorkflowProcessTemplateRepository repository)
        {
            _notifier = notifier;
            _repository = repository;
        }
        public async Task<List<PresentationNotifierModel>> Handle(DeleteWorkflowProcessTemplateCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Delete(item);

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
