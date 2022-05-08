using AutoMapper;
using MES.Application.Interfaces.Workflow;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowTempInfo;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;

namespace MES.Application.Services.Workflow
{
    public class WorkflowTempInfoService : Service<WorkflowTempInfo, WorkflowTempInfoViewModel, CreateWorkflowTempInfoCommand, EditWorkflowTempInfoCommand, DeleteWorkflowTempInfoCommand> , IWorkflowTempInfoService
    {
        public WorkflowTempInfoService(IWorkflowTempInfoRepository repository, IMediatorHandler bus, IMapper autoMapper, IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache) : base(memoryCache, httpContextAccessor, repository, bus, autoMapper, new CreateWorkflowTempInfoCommand(), new EditWorkflowTempInfoCommand(), new DeleteWorkflowTempInfoCommand())
        {

        }
    }
}
