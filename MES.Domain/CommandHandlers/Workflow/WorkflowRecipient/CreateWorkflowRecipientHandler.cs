using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowRecipient;
using MES.Domain.Interfaces.Workflow;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowRecipient
{
    public class CreateWorkflowRecipientHandler : IRequestHandler<CreateWorkflowRecipientCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowRecipientRepository _repository;

        public CreateWorkflowRecipientHandler(IMapper mapper, IPresentationNotifier notifier, IWorkflowRecipientRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateWorkflowRecipientCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.Workflow.WorkflowRecipient>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
