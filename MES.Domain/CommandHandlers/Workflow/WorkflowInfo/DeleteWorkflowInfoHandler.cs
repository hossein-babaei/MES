using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowInfo;
using MES.Domain.Interfaces.Workflow;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowInfo
{
    public class DeleteWorkflowInfoHandler : IRequestHandler<DeleteWorkflowInfoCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowInfoRepository _repository;

        public DeleteWorkflowInfoHandler(IMapper mapper, IPresentationNotifier notifier, IWorkflowInfoRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(DeleteWorkflowInfoCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Delete((Models.Workflow.WorkflowInfo)_mapper.Map(request, item, typeof(DeleteWorkflowInfoCommand), typeof(Models.Workflow.WorkflowInfo)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
