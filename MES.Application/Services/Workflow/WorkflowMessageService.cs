using AutoMapper;
using MES.Application.Interfaces.Workflow;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowMessage;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Services.Workflow
{
    public class WorkflowMessageService : Service<WorkflowMessage, WorkflowMessageViewModel, CreateWorkflowMessageCommand, EditWorkflowMessageCommand, DeleteWorkflowMessageCommand>, IWorkflowMessageService
    {
        public WorkflowMessageService(IWorkflowMessageRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateWorkflowMessageCommand(), new EditWorkflowMessageCommand(), new DeleteWorkflowMessageCommand())
        {
        }

        public Task<List<WorkflowMessageSidebarViewModel>> GetSidebar(int pageNumber, int pageSize, string userId, string categoryRowId)
        {
            
            throw new global::System.NotImplementedException();
        }
    }
}
