using AutoMapper;
using MES.Application.Interfaces.WorkflowProcess;
using MES.Application.ViewModels.WorkflowProcess;
using MES.Domain.Commands.WorkflowProcess.WorkflowProcessTemplate;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.WorkflowProcess;
using MES.Domain.Models.WorkflowProcess;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;

namespace MES.Application.Services.WorkflowProcess
{
    public class WorkflowProcessTemplateService : Service<WorkflowProcessTemplate, WorkflowProcessTemplateViewModel, CreateWorkflowProcessTemplateCommand, EditWorkflowProcessTemplateCommand, DeleteWorkflowProcessTemplateCommand>, IWorkflowProcessTemplateService
    {
        public WorkflowProcessTemplateService(IWorkflowProcessTemplateRepository repository, IMediatorHandler bus, IMapper autoMapper, IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache) : base(memoryCache, httpContextAccessor, repository, bus, autoMapper, new CreateWorkflowProcessTemplateCommand(), new EditWorkflowProcessTemplateCommand(), new DeleteWorkflowProcessTemplateCommand())
        {
        }
    }
}
