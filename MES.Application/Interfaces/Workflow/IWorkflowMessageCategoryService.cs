using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowMessageCategory;
using MES.Domain.Models.Workflow;

namespace MES.Application.Interfaces.Workflow
{
    public interface IWorkflowMessageCategoryService : IService<WorkflowMessageCategory, WorkflowMessageCategoryViewModel, CreateWorkflowMessageCategoryCommand, EditWorkflowMessageCategoryCommand, DeleteWorkflowMessageCategoryCommand>
    {
    }
}
