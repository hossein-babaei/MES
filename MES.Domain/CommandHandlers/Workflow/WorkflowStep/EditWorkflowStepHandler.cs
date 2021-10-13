using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowStep;
using MES.Domain.Interfaces.Workflow;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowStep
{
    public class EditWorkflowStepHandler : IRequestHandler<EditWorkflowStepCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowStepRepository _repository;

        public EditWorkflowStepHandler(IMapper mapper, IPresentationNotifier notifier, IWorkflowStepRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditWorkflowStepCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.Workflow.WorkflowStep)_mapper.Map(request, item, typeof(EditWorkflowStepCommand), typeof(Models.Workflow.WorkflowStep)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
