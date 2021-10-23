using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowMessageCategory;
using MES.Domain.Models.Workflow;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.Workflow
{
    public interface IWorkflowMessageCategoryService : IService<WorkflowMessageCategory, WorkflowMessageCategoryViewModel, CreateWorkflowMessageCategoryCommand, EditWorkflowMessageCategoryCommand, DeleteWorkflowMessageCategoryCommand>
    {
        Task<List<WorkflowMessageCategoryViewModel>> GetByUserId(string userId);
    }
}
