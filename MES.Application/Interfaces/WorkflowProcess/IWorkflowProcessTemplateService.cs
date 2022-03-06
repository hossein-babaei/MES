using MES.Application.ViewModels.WorkflowProcess;
using MES.Domain.Commands.WorkflowProcess.WorkflowProcessTemplate;
using MES.Domain.Models.WorkflowProcess;

namespace MES.Application.Interfaces.WorkflowProcess
{
    public interface IWorkflowProcessTemplateService : IService<WorkflowProcessTemplate, WorkflowProcessTemplateViewModel, CreateWorkflowProcessTemplateCommand, EditWorkflowProcessTemplateCommand, DeleteWorkflowProcessTemplateCommand>
    {
    }
}
