using AutoMapper;
using MES.Application.Interfaces.Workflow;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowMessageCategory;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;

namespace MES.Application.Services.Workflow
{
    public class WorkflowMessageCategoryService : Service<WorkflowMessageCategory, WorkflowMessageCategoryViewModel, CreateWorkflowMessageCategoryCommand, EditWorkflowMessageCategoryCommand, DeleteWorkflowMessageCategoryCommand>, IWorkflowMessageCategoryService
    {
        public WorkflowMessageCategoryService(IWorkflowMessageCategoryRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateWorkflowMessageCategoryCommand(), new EditWorkflowMessageCategoryCommand(), new DeleteWorkflowMessageCategoryCommand())
        {
        }
    }
}
