using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowRecipient;
using MES.Domain.Interfaces.Workflow;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowRecipient
{
    public class EditWorkflowRecipientHandler : IRequestHandler<EditWorkflowRecipientCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowRecipientRepository _repository;

        public EditWorkflowRecipientHandler(IMapper mapper, IPresentationNotifier notifier, IWorkflowRecipientRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditWorkflowRecipientCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.Workflow.WorkflowRecipient)_mapper.Map(request, item, typeof(EditWorkflowRecipientCommand), typeof(Models.Workflow.WorkflowRecipient)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
