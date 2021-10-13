using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowMessageCategory;
using MES.Domain.Interfaces.Workflow;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowMessageCategory
{
    public class CreateWorkflowMessageCategoryHandler : IRequestHandler<CreateWorkflowMessageCategoryCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowMessageCategoryRepository _repository;

        public CreateWorkflowMessageCategoryHandler(IMapper mapper, IPresentationNotifier notifier, IWorkflowMessageCategoryRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateWorkflowMessageCategoryCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.Workflow.WorkflowMessageCategory>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
