using AutoMapper;
using MES.Application.Interfaces.WorkflowProcess;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.WorkflowProcess;
using MES.Domain.Commands.WorkflowProcess.WorkflowProcessTemplate;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.WorkflowProcess;
using MES.Domain.Models.WorkflowProcess;

namespace MES.Application.Services.WorkflowProcess
{
    public class WorkflowProcessTemplateService : Service<WorkflowProcessTemplate, WorkflowProcessTemplateViewModel, CreateWorkflowProcessTemplateCommand, EditWorkflowProcessTemplateCommand, DeleteWorkflowProcessTemplateCommand>, IWorkflowProcessTemplateService
    {
        public WorkflowProcessTemplateService(IWorkflowProcessTemplateRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateWorkflowProcessTemplateCommand(), new EditWorkflowProcessTemplateCommand(), new DeleteWorkflowProcessTemplateCommand())
        {
        }
    }
}
