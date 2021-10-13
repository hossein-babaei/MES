using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowMessage;
using MES.Domain.Interfaces.Workflow;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowMessage
{
    public class CreateWorkflowMessageHandler : IRequestHandler<CreateWorkflowMessageCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowMessageRepository _repository;

        public CreateWorkflowMessageHandler(IMapper mapper, IPresentationNotifier notifier, IWorkflowMessageRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateWorkflowMessageCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.Workflow.WorkflowMessage>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
