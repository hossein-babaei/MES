using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowStep;
using MES.Domain.Interfaces.Workflow;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowStep
{
    public class CreateWorkflowStepHandler : IRequestHandler<CreateWorkflowStepCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowStepRepository _repository;

        public CreateWorkflowStepHandler(IMapper mapper, IPresentationNotifier notifier, IWorkflowStepRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateWorkflowStepCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.Workflow.WorkflowStep>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
