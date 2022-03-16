using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.SupportTicketing.SupportTicketingRoom.Custom;
using MES.Domain.Interfaces.SupportTicketing;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingRoom.Custom
{
    public class SaveNewTicketHandler : IRequestHandler<SaveNewTicketCommand, List<PresentationNotifierModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPresentationNotifier _notifier;
        private readonly ISupportTicketingRoomRepository _supportTicketingRoomRepository;

        public SaveNewTicketHandler(IUnitOfWork unitOfWork, IPresentationNotifier notifier, ISupportTicketingRoomRepository supportTicketingRoomRepository)
        {
            _unitOfWork = unitOfWork;
            _notifier = notifier;
            _supportTicketingRoomRepository = supportTicketingRoomRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(SaveNewTicketCommand request, CancellationToken cancellationToken)
        {
            var ticketRoom = new Models.SupportTicketingRoom
            {
                FunctionId = request.FunctionId,
                StartedByUserId = request.UserId,
                Status = SupportTicketingStatus.Open,
                SubModuleId = request.SubModuleId,
                SupporterId = request.SuppoorterId,
                Subject = request.Subject,
                SupportTicketingTypeId = request.SupportTicketingTypeId,
                TicketCode = "To Do",
                RowId = request.RoomRowId
            };

            ticketRoom.SupportTicketingMessages_SupportTicketingRoomId = new List<Models.SupportTicketingMessage>
            {
                new Models.SupportTicketingMessage
                {
                    SupportTicketingRoomId = ticketRoom.Id,
                    Content = request.Content,
                    SenderId = request.UserId,
                    Attachment = string.IsNullOrEmpty(request.AttachmentName) ? "" : request.AttachmentName,
                    AttachmentName = string.IsNullOrEmpty(request.AttachmentRealName) ? "" : request.AttachmentRealName,
                }
            };

            _supportTicketingRoomRepository.Add(ticketRoom);

            try
            {
                await _unitOfWork.CommitAsync();
            }
            catch (Exception)
            {
                throw;
            }

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
