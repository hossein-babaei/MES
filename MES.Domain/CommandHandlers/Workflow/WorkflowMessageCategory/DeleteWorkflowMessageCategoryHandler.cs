using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowMessageCategory;
using MES.Domain.Interfaces.Workflow;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowMessageCategory
{
    public class DeleteWorkflowMessageCategoryHandler : IRequestHandler<DeleteWorkflowMessageCategoryCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowMessageCategoryRepository _repository;

        public DeleteWorkflowMessageCategoryHandler(IMapper mapper, IPresentationNotifier notifier, IWorkflowMessageCategoryRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(DeleteWorkflowMessageCategoryCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Delete((Models.Workflow.WorkflowMessageCategory)_mapper.Map(request, item, typeof(DeleteWorkflowMessageCategoryCommand), typeof(Models.Workflow.WorkflowMessageCategory)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
