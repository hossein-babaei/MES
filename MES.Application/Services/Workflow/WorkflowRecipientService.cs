using AutoMapper;
using MES.Application.Interfaces.Workflow;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowRecipient;
using MES.Domain.Commands.Workflow.WorkflowRecipient.Custom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Services.Workflow
{
    public class WorkflowRecipientService : Service<WorkflowRecipient, WorkflowRecipientViewModel, CreateWorkflowRecipientCommand, EditWorkflowRecipientCommand, DeleteWorkflowRecipientCommand>, IWorkflowRecipientService
    {
        private readonly IMediatorHandler _bus;
        public WorkflowRecipientService(IWorkflowRecipientRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateWorkflowRecipientCommand(), new EditWorkflowRecipientCommand(), new DeleteWorkflowRecipientCommand())
        {
            _bus = bus;
        }

        public async Task<List<PresentationNotifierModel>> UpdateIsDeletedByMessageRowId(string messageRowId, string receiverId)
        {
            return await _bus.SendCommand(new UpdateIsDeletedByMessageRowIdCommand() { MessageRowId = messageRowId, ReceiverId = receiverId });
        }

        public async Task<List<PresentationNotifierModel>> UpdateIsReadByMessageRowId(string messageRowId, string receiverId)
        {
            return await _bus.SendCommand(new UpdateIsReadByMessageRowIdCommand() { MessageRowId = messageRowId, ReceiverId = receiverId });
        }
    }
}
