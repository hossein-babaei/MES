using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.WorkflowProcess.WorkflowProcessTemplate;
using MES.Domain.Interfaces.WorkflowProcess;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.WorkflowProcess.WorkflowProcessTemplate
{
    public class EditWorkflowProcessTemplateHandler : IRequestHandler<EditWorkflowProcessTemplateCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IWorkflowProcessTemplateRepository _repository;

        public EditWorkflowProcessTemplateHandler(IMapper mapper, IPresentationNotifier notifier, IWorkflowProcessTemplateRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditWorkflowProcessTemplateCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.WorkflowProcess.WorkflowProcessTemplate)_mapper.Map(request, item, typeof(EditWorkflowProcessTemplateCommand), typeof(Models.WorkflowProcess.WorkflowProcessTemplate)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
