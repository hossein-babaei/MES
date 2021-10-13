using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowMessage;
using MES.Domain.Interfaces.Workflow;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowMessage
{
    public class DeleteWorkflowMessageHandler : IRequestHandler<DeleteWorkflowMessageCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowMessageRepository _repository;

        public DeleteWorkflowMessageHandler(IMapper mapper, IPresentationNotifier notifier, IWorkflowMessageRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(DeleteWorkflowMessageCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Delete((Models.Workflow.WorkflowMessage)_mapper.Map(request, item, typeof(DeleteWorkflowMessageCommand), typeof(Models.Workflow.WorkflowMessage)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
