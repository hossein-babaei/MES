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
    public class DeleteWorkflowRecipientHandler : IRequestHandler<DeleteWorkflowRecipientCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowRecipientRepository _repository;

        public DeleteWorkflowRecipientHandler(IMapper mapper, IPresentationNotifier notifier, IWorkflowRecipientRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(DeleteWorkflowRecipientCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Delete((Models.Workflow.WorkflowRecipient)_mapper.Map(request, item, typeof(DeleteWorkflowRecipientCommand), typeof(Models.Workflow.WorkflowRecipient)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
