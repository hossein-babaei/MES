using AutoMapper;
using MES.Application.Interfaces.Workflow;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowRecipient;
using MES.Domain.Commands.Workflow.WorkflowRecipient.Custom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.Workflow
{
    public class WorkflowRecipientService : Service<WorkflowRecipient, WorkflowRecipientViewModel, CreateWorkflowRecipientCommand, EditWorkflowRecipientCommand, DeleteWorkflowRecipientCommand>, IWorkflowRecipientService
    {
        private readonly IMediatorHandler _bus;
        private readonly IWorkflowRecipientRepository _repository;
        private readonly IWorkflowMessageRepository _messageRepository;
        public WorkflowRecipientService(IWorkflowRecipientRepository repository, IWorkflowMessageRepository messageRepository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateWorkflowRecipientCommand(), new EditWorkflowRecipientCommand(), new DeleteWorkflowRecipientCommand())
        {
            _bus = bus;
            _repository = repository;
            _messageRepository = messageRepository;
        }

        public async Task<List<PresentationNotifierModel>> ChangeIsRead(string messageRowId, string modifierId)
        {
            return await _bus.SendCommand(new ChangeIsReadCommand 
            {
                RowId = messageRowId,
                ModifierId = modifierId
            });
        }

        public async Task<bool> CheckUserIdInReceivers(string messageRowId, string userId)
        {
            return await _repository.Get().AnyAsync(a => a.ReceiverUserId.Equals(userId) && a.MessageId.Equals(_messageRepository.Get().AsNoTracking().Where(a => a.RowId.Equals(messageRowId)).Select(a => a.Id).First()));
        }

        public async Task<List<PresentationNotifierModel>> MoveToFolder(string messageRowId, string destinationType, string categoryRowId, string modifierId)
        {


            return await _bus.SendCommand(new MoveToFolderCommand
            {
                RowId = messageRowId,
                CategoryRowId = categoryRowId,
                DestinationType = destinationType,
                ModifierId = modifierId
            });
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
