using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowInfo.Custom;
using MES.Domain.Interfaces.Workflow;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowInfo.Custom
{
    public class CloseWorkflowHandler : IRequestHandler<CloseWorkflowCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowInfoRepository _repository;
        private readonly IWorkflowTempInfoRepository _tempInfoRepository;

        public CloseWorkflowHandler(IPresentationNotifier notifier, IWorkflowInfoRepository repository, IWorkflowTempInfoRepository tempInfoRepository)
        {
            _notifier = notifier;
            _repository = repository;
            _tempInfoRepository = tempInfoRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CloseWorkflowCommand request, CancellationToken cancellationToken)
        {
            var workflowInfo = await _tempInfoRepository.Get().Where(a => a.DataRowId.Equals(request.DataRowId) && a.WorkflowProcessTemplateId.Equals(request.ProcessTemplateId))
                .Include(a => a.WorkflowInfo).Select(a => a.WorkflowInfo).FirstOrDefaultAsync();

            if (workflowInfo == null)
            {
                _notifier.RaiseError("", "");
                return await Task.FromResult(_notifier.GetAll());
            }

            workflowInfo.IsClosed = true;
            workflowInfo.ModifierUserId = request.UserId;

            _repository.Update(workflowInfo);

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
