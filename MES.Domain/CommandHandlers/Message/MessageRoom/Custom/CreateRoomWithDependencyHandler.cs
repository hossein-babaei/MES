using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.Message.MessageRoom.Custom;
using MES.Domain.Interfaces.Message;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Message.MessageRoom.Custom
{
    public class CreateRoomWithDependencyHandler : IRequestHandler<CreateRoomWithDependencyCommand, List<PresentationNotifierModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPresentationNotifier _notifier;
        private readonly IMessageRoomRepository _messageRoomRepository;

        public CreateRoomWithDependencyHandler(IUnitOfWork unitOfWork, IPresentationNotifier notifier, IMessageRoomRepository messageRoomRepository)
        {
            _unitOfWork = unitOfWork;
            _notifier = notifier;
            _messageRoomRepository = messageRoomRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateRoomWithDependencyCommand request, CancellationToken cancellationToken)
        {
            List<string> selectedUsers = new();
            if (!string.IsNullOrWhiteSpace(request.CommaSepratedSlectedUsers))
                selectedUsers = request.CommaSepratedSlectedUsers.Split(',').ToList();

            selectedUsers.Add(request.UserId);

            var room = new Models.Message.MessageRoom
            {
                StartedByUserId = request.UserId
            };

            room.MessageGroup = new Models.Message.MessageGroup
            {
                MessageRoomId = room.Id,
                Type = request.GroupType,
                OwnerUserId = request.UserId,
                Title = request.Title
            };

            room.MessageRoomUsers_MessageRoomId = new List<Models.Message.MessageRoomUser>();

            foreach (var user in selectedUsers)
            {
                room.MessageRoomUsers_MessageRoomId.Add(new Models.Message.MessageRoomUser
                {
                    MessageRoomId = room.Id,
                    UserId = user
                });
            }

            if (!string.IsNullOrWhiteSpace(request.GroupAvatar))
            {
                room.MessageGroup.Avatar = request.GroupAvatar;
            }

            _messageRoomRepository.Add(room);

            try
            {
                await _unitOfWork.CommitAsync();

                room.GroupId = room.MessageGroup.Id;

                await _unitOfWork.CommitAsync();
                return await Task.FromResult(_notifier.GetAll());
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
