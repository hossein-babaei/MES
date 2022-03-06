using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.WorkflowProcess.WorkflowProcessTemplate;
using MES.Domain.Interfaces.WorkflowProcess;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.WorkflowProcess.WorkflowProcessTemplate
{
    public class CreateWorkflowProcessTemplateHandler : IRequestHandler<CreateWorkflowProcessTemplateCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowProcessTemplateRepository _repository;

        public CreateWorkflowProcessTemplateHandler(IMapper mapper, IPresentationNotifier notifier, IWorkflowProcessTemplateRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateWorkflowProcessTemplateCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.WorkflowProcess.WorkflowProcessTemplate>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
