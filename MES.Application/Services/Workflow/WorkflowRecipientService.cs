using AutoMapper;
using MES.Application.Interfaces.Workflow;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowRecipient;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;

namespace MES.Application.Services.Workflow
{
    public class WorkflowRecipientService : Service<WorkflowRecipient, WorkflowRecipientViewModel, CreateWorkflowRecipientCommand, EditWorkflowRecipientCommand, DeleteWorkflowRecipientCommand>, IWorkflowRecipientService
    {
        public WorkflowRecipientService(IWorkflowRecipientRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateWorkflowRecipientCommand(), new EditWorkflowRecipientCommand(), new DeleteWorkflowRecipientCommand())
        {
        }
    }
}
