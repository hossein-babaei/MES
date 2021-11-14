using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowMessage;
using MES.Domain.Models.Workflow;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.Workflow
{
    public interface IWorkflowMessageService : IService<WorkflowMessage, WorkflowMessageViewModel, CreateWorkflowMessageCommand, EditWorkflowMessageCommand, DeleteWorkflowMessageCommand>
    {
        Task<List<PresentationNotifierModel>> SaveReply(string userId, long messageId, long workflowStepId, string subject, string receiverId, string messageContent, string attachments);
        Task<List<PresentationNotifierModel>> SaveForward(string userId, long messageId, long workflowStepId, string subject, string receivers, string messageContent, string attachments);
        Task<int> UnreadWorkflowMessageCount(string userId);
        Task<WorkflowMessageContentViewModel> GetMessageContent(string messageRowId, string type);
        Task<List<WorkflowMessageSidebarViewModel>> GetSidebar(int pageNumber, int pageSize, string userId, string categoryRowId, string status);
        Task<List<WorkflowMessageSidebarViewModel>> SearchSidebar(int pageNumber, int pageSize, string userId, string categoryRowId, string status, string searchCategory, string keyword);
        Task<List<WorkflowMessageSidebarViewModel>> UpdateIsDone(string dataRowId, long processTemplateId, string modifierUserId, int stepSequence, bool isDone);
    }
}
