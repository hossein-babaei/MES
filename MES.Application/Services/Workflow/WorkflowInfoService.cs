using AutoMapper;
using MES.Application.Interfaces.Workflow;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowInfo;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;

namespace MES.Application.Services.Workflow
{
    public class WorkflowInfoService : Service<WorkflowInfo, WorkflowInfoViewModel, CreateWorkflowInfoCommand, EditWorkflowInfoCommand, DeleteWorkflowInfoCommand>, IWorkflowInfoService
    {
        public WorkflowInfoService(IWorkflowInfoRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateWorkflowInfoCommand(), new EditWorkflowInfoCommand(), new DeleteWorkflowInfoCommand())
        {
        }
    }
}
