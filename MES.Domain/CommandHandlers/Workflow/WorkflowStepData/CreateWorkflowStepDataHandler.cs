using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowStepData;
using MES.Domain.Interfaces.Workflow;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowStepData
{
    public class CreateWorkflowStepDataHandler : IRequestHandler<CreateWorkflowStepDataCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowStepDataRepository _repository;

        public CreateWorkflowStepDataHandler(IMapper mapper, IPresentationNotifier notifier, IWorkflowStepDataRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateWorkflowStepDataCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.Workflow.WorkflowStepData>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
