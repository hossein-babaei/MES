using MediatR;
using MES.Application.Library.Models;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.Message.Message.Custom;
using MES.Domain.Interfaces.Message;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Message.Message.Custom
{
    public class SaveChatMessageHandler : IRequestHandler<SaveChatMessageCustomCommand, SaveChatMessageOutputModel>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMessageRepository _messageRepository;
        private readonly IMessageRoomRepository _messageRoomRepository;

        public SaveChatMessageHandler(IUnitOfWork unitOfWork, IMessageRepository messageRepository, IMessageRoomRepository messageRoomRepository)
        {
            _unitOfWork = unitOfWork;
            _messageRepository = messageRepository;
            _messageRoomRepository = messageRoomRepository;
        }

        public async Task<SaveChatMessageOutputModel> Handle(SaveChatMessageCustomCommand request, CancellationToken cancellationToken)
        {
            var output = new SaveChatMessageOutputModel();
            if (request.Type == "User")
            {
                if (string.IsNullOrEmpty(request.RoomId))
                {
                    var room = new Models.Message.MessageRoom
                    {
                        StartedByUserId = request.UserId
                    };

                    room.MessageRoomUsers_MessageRoomId = new List<Models.Message.MessageRoomUser>
                {
                new Models.Message.MessageRoomUser
                {
                    MessageRoomId = room.Id,
                    UserId = request.UserId
                },
                new Models.Message.MessageRoomUser
                {
                    MessageRoomId = room.Id,
                    UserId = request.ItemId
                }
                };

                    var msg = new Models.Message.Message
                    {
                        MessageFile = string.IsNullOrEmpty(request.FileName) ? null : request.FileName,
                        MessageContent = request.Message,
                        MessageRoomId = room.Id,
                        SenderId = request.UserId
                    };
                    output.MessageRowId = msg.RowId;

                    if (request.ReplyMessageId != 0L)
                        msg.ReplyMessageId = request.ReplyMessageId;

                    room.Messages_MessageRoomId = new List<Models.Message.Message> { msg };

                    msg.MessageRecipients_MessageId = new List<Models.Message.MessageRecipient>
                {
                    new Models.Message.MessageRecipient
                {
                    IsRead = false,
                    MessageId = msg.Id,
                    UserId = request.ItemId
                }
                };

                    _messageRoomRepository.Add(room);
                    try
                    {
                        await _unitOfWork.CommitAsync();

                        output.RoomId = room.RowId;
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
                else
                {
                    var room = await _messageRoomRepository.Get().Where(a => a.RowId.Equals(request.RoomId)).AsNoTracking().FirstAsync();
                    room.UpdatedAt = DateTime.Now;
                    _messageRoomRepository.Update(room);


                    var msg = new Models.Message.Message
                    {
                        MessageFile = string.IsNullOrEmpty(request.FileName) ? null : request.FileName,
                        MessageContent = request.Message,
                        MessageRoomId = room.Id,
                        SenderId = request.UserId
                    };
                    output.MessageRowId = msg.RowId;

                    if (request.ReplyMessageId != 0L)
                        msg.ReplyMessageId = request.ReplyMessageId;

                    if (request.RoomStatus.Any(a => a.UserId.Equals(request.ItemId) && a.RoomId.Equals(room.Id)))
                    {

                        msg.MessageRecipients_MessageId = new List<Models.Message.MessageRecipient>
                {
                    new Models.Message.MessageRecipient
                {
                        ReadDateTime = DateTime.Now,
                    IsRead = true,
                    MessageId = msg.Id,
                    UserId = request.ItemId
                }
                };

                        output.IsRead = true;

                    }
                    else
                    {

                        msg.MessageRecipients_MessageId = new List<Models.Message.MessageRecipient>
                {
                    new Models.Message.MessageRecipient
                {
                    IsRead = false,
                    MessageId = msg.Id,
                    UserId = request.ItemId
                }
                };

                    }

                    _messageRepository.Add(msg);

                    try
                    {
                        await _unitOfWork.CommitAsync();
                        output.RoomId = room.RowId;
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
            }
            else
            {
                var room = await _messageRoomRepository.Get().AsNoTracking().Where(a => a.RowId.Equals(request.RoomId)).FirstAsync();
                room.UpdatedAt = DateTime.Now;
                _messageRoomRepository.Update(room);


                var msg = new Models.Message.Message
                {
                    MessageFile = string.IsNullOrEmpty(request.FileName) ? null : request.FileName,
                    MessageContent = request.Message,
                    MessageRoomId = room.Id,
                    SenderId = request.UserId
                };
                output.MessageRowId = msg.RowId;

                if (request.ReplyMessageId != 0L)
                    msg.ReplyMessageId = request.ReplyMessageId;


                int readCount = 0;
                msg.MessageRecipients_MessageId = new List<Models.Message.MessageRecipient>();

                foreach (var user in request.Receivers)
                {
                    if (request.RoomStatus.Any(a => a.UserId.Equals(user) && a.RoomId.Equals(room.Id)))
                    {

                        msg.MessageRecipients_MessageId.Add(new Models.Message.MessageRecipient
                        {
                            ReadDateTime = DateTime.Now,
                            IsRead = true,
                            MessageId = msg.Id,
                            UserId = user
                        });

                        readCount++;

                    }
                    else
                    {

                        msg.MessageRecipients_MessageId.Add(new Models.Message.MessageRecipient
                        {
                            IsRead = false,
                            MessageId = msg.Id,
                            UserId = user
                        });

                    }
                }

                if (readCount == request.Receivers.Count)
                    output.IsRead = true;

                _messageRepository.Add(msg);

                try
                {
                    await _unitOfWork.CommitAsync();
                    output.RoomId = room.RowId;
                }
                catch (Exception)
                {
                    throw;
                }
            }
            return output;
        }
    }
}
