using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Workflow.WorkflowTempInfo;
using MES.Domain.Interfaces.Workflow;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowTempInfo
{
    public class CreateWorkflowTempInfoHandler : IRequestHandler<CreateWorkflowTempInfoCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowTempInfoRepository _repository;

        public CreateWorkflowTempInfoHandler(IMapper mapper, IPresentationNotifier notifier, IWorkflowTempInfoRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateWorkflowTempInfoCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.Workflow.WorkflowTempInfo>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
