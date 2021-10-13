using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowStepData;
using MES.Domain.Interfaces.Workflow;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowStepData
{
    public class DeleteWorkflowStepDataHandler : IRequestHandler<DeleteWorkflowStepDataCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowStepDataRepository _repository;

        public DeleteWorkflowStepDataHandler(IMapper mapper, IPresentationNotifier notifier, IWorkflowStepDataRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(DeleteWorkflowStepDataCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Delete((Models.Workflow.WorkflowStepData)_mapper.Map(request, item, typeof(DeleteWorkflowStepDataCommand), typeof(Models.Workflow.WorkflowStepData)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
