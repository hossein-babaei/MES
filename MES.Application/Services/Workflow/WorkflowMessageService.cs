using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.Workflow;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowMessage;
using MES.Domain.Commands.Workflow.WorkflowMessage.Custom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.Workflow
{
    public class WorkflowMessageService : Service<WorkflowMessage, WorkflowMessageViewModel, CreateWorkflowMessageCommand, EditWorkflowMessageCommand, DeleteWorkflowMessageCommand>, IWorkflowMessageService
    {
        private readonly IMapper _autoMapper;
        private readonly IMediatorHandler _bus;
        private readonly IWorkflowMessageRepository _repository;
        private readonly ISystemAttachmentRepository _attachmentRepository;

        public WorkflowMessageService(IWorkflowMessageRepository repository, ISystemAttachmentRepository attachmentRepository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateWorkflowMessageCommand(), new EditWorkflowMessageCommand(), new DeleteWorkflowMessageCommand())
        {
            _bus = bus;
            _repository = repository;
            _autoMapper = autoMapper;
            _attachmentRepository = attachmentRepository;
        }

        public async Task<WorkflowMessageContentViewModel> GetMessageContent(string messageRowId, string type)
        {
            var content = await _repository.GetWorkflowMessageContent(messageRowId, type).AsNoTracking().ProjectTo<WorkflowMessageContentViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync();

            if (!string.IsNullOrEmpty(content.Attachment))
            {
                content.Attachments = new List<ContentAttachment>();

                var ids = content.Attachment.Split(',').ToList().Select(long.Parse).ToList();

                var attachments = await _attachmentRepository.Get().AsNoTracking().Where(a => ids.Contains(a.Id)).ToListAsync();
                foreach (var item in attachments)
                    content.Attachments.Add(new ContentAttachment
                    {
                        FileExtension = item.FileExtension,
                        FileLocation = item.FileLocation,
                        Name = item.Name,
                        FileName = item.FileName,
                        FileSize = item.FileSize,
                        RowId = item.RowId
                    });
            }

            if (content.RelatedMessageId.HasValue)
                content.RelatedMessages = await _repository.GetWorkflowMessageRelatedContents(content.Id, content.WorkflowStepId)
                    .AsNoTracking().ProjectTo<WorkflowMessageContentViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.Id).ToListAsync();

            return content;
        }

        public async Task<List<WorkflowMessageSidebarViewModel>> GetSidebar(int pageNumber, int pageSize, string userId, string requestType, string categoryRowId, string status, bool isDone)
        {
            return await _repository.GetWorkflowSidebarMessages(userId, requestType, categoryRowId, status, isDone)
                .OrderByDescending(a => a.MessageTime).Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .ProjectTo<WorkflowMessageSidebarViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<PresentationNotifierModel>> SaveForward(string userId, long messageId, long workflowStepId, string subject, string receivers, string messageContent, string attachments)
        {
            var cmd = new SaveForwardCommand() { UserId = userId, MessageId = messageId, WorkflowStepId = workflowStepId, Subject = subject, Receivers = receivers, MessageContent = messageContent, Attachments = attachments };
            return await _bus.SendCommand(cmd);
        }

        public async Task<List<PresentationNotifierModel>> SaveReply(string userId, long messageId, long workflowStepId, string subject, string receiverId, string messageContent, string attachments)
        {
            var cmd = new SaveReplyCommand() { UserId = userId, MessageId = messageId, WorkflowStepId = workflowStepId, Subject = subject, ReceiverId = receiverId, MessageContent = messageContent, Attachments = attachments };
            return await _bus.SendCommand(cmd);
        }

        public async Task<List<WorkflowMessageSidebarViewModel>> SearchSidebar(int pageNumber, int pageSize, string userId, string requestType, string categoryRowId, string status, string searchCategory, string keyword, bool isDone)
        {
            return await _repository.GetWorkflowSidebarMessagesAsSearch(userId, requestType, categoryRowId, status, searchCategory, keyword, isDone)
                .OrderByDescending(a => a.MessageTime).Skip((pageNumber - 1) * pageSize).Take(pageSize)
                .ProjectTo<WorkflowMessageSidebarViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<int> UnreadWorkflowMessageCount(string userId)
        {
            return await _repository.GetUnreadWorkflowMessageCount(userId).AsNoTracking().CountAsync();
        }
    }
}
