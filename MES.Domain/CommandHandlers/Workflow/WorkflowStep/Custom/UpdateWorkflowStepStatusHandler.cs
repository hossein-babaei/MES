using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowStep.Custom;
using MES.Domain.Interfaces.Workflow;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowStep.Custom
{
    public class UpdateWorkflowStepStatusHandler : IRequestHandler<UpdateWorkflowStepStatusCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowStepRepository _repository;
        private readonly IWorkflowTempInfoRepository _tempInfoRepository;

        public UpdateWorkflowStepStatusHandler(IPresentationNotifier notifier, IWorkflowStepRepository repository, IWorkflowTempInfoRepository tempInfoRepository)
        {
            _notifier = notifier;
            _repository = repository;
            _tempInfoRepository = tempInfoRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(UpdateWorkflowStepStatusCommand request, CancellationToken cancellationToken)
        {
            var step = await _repository.Get().Include(a => a.WorkflowMessages_WorkflowStepId).AsNoTracking().Where(a => a.WorkflowInfoId.Equals(
                _tempInfoRepository.Get().AsNoTracking().Where(a => a.DataRowId.Equals(request.DataRowId) && a.WorkflowProcessTemplateId.Equals(request.ProcessTemplateId))
                .Select(a => a.WorkflowInfoId).First()
                ) && a.StepSequence.Equals(request.StepSequence)).FirstOrDefaultAsync();

            if (step == null)
            {
                _notifier.RaiseError("", "");
                return await Task.FromResult(_notifier.GetAll());
            }

            step.Status = request.Status;
            step.ModifierId = request.ModifierUserId;

            //updating messages isDone
            foreach (var message in step.WorkflowMessages_WorkflowStepId)
                message.IsDone = true;
            
            _repository.Update(step);

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
