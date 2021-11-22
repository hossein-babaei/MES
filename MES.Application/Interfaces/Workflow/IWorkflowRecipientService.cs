using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowRecipient;
using MES.Domain.Models.Workflow;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.Workflow
{
    public interface IWorkflowRecipientService : IService<WorkflowRecipient, WorkflowRecipientViewModel, CreateWorkflowRecipientCommand, EditWorkflowRecipientCommand, DeleteWorkflowRecipientCommand>
    {
        Task<bool> CheckUserIdInReceivers(string messageRowId, string userId);
        Task<List<PresentationNotifierModel>> ChangeIsRead(string messageRowId, string modifierId);
        Task<List<PresentationNotifierModel>> MoveToFolder(string messageRowId, string destinationType, string categoryRowId, string modifierId);
        Task<List<PresentationNotifierModel>> UpdateIsDeletedByMessageRowId(string messageRowId, string receiverId);
        Task<List<PresentationNotifierModel>> UpdateIsReadByMessageRowId(string messageRowId, string receiverId);
    }
}
