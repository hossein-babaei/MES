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
    public class EditWorkflowMessageCategoryHandler : IRequestHandler<EditWorkflowMessageCategoryCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowMessageCategoryRepository _repository;

        public EditWorkflowMessageCategoryHandler(IMapper mapper, IPresentationNotifier notifier, IWorkflowMessageCategoryRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditWorkflowMessageCategoryCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.Workflow.WorkflowMessageCategory)_mapper.Map(request, item, typeof(EditWorkflowMessageCategoryCommand), typeof(Models.Workflow.WorkflowMessageCategory)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
