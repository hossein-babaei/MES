using AutoMapper;
using MES.Application.Interfaces.Workflow;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowTempInfo;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;

namespace MES.Application.Services.Workflow
{
    public class WorkflowTempInfoService : Service<WorkflowTempInfo, WorkflowTempInfoViewModel, CreateWorkflowTempInfoCommand, EditWorkflowTempInfoCommand, DeleteWorkflowTempInfoCommand> , IWorkflowTempInfoService
    {
        public WorkflowTempInfoService(IWorkflowTempInfoRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateWorkflowTempInfoCommand(), new EditWorkflowTempInfoCommand(), new DeleteWorkflowTempInfoCommand())
        {

        }
    }
}
