using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Message.MessageGroup.Custom;
using MES.Domain.Interfaces.Message;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Message.MessageGroup.Custom
{
    public class EditMessageGroupCustomHandler : IRequestHandler<EditMessageGroupCustomCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly IMessageGroupRepository _repository;
        private readonly IMessageRoomUserRepository _messageRoomUserRepository;

        public EditMessageGroupCustomHandler(IPresentationNotifier notifier, IMessageGroupRepository repository, IMessageRoomUserRepository messageRoomUserRepository)
        {
            _notifier = notifier;
            _repository = repository;
            _messageRoomUserRepository = messageRoomUserRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditMessageGroupCustomCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().Include(a => a.MessageRoom).ThenInclude(a => a.MessageRoomUsers_MessageRoomId).FirstOrDefaultAsync(a => a.RowId.Equals(request.RowId));
            if (item is null)
            {
                _notifier.RaiseError("Error", Application.Library.Messages.ErrorMessage.ItemNotFound);
                return await Task.FromResult(_notifier.GetAll());
            }

            if (request.Avatar != null)
            {
                //uploading file without size and type limit for now

                if (!Directory.Exists(request.UploadPath))
                    Directory.CreateDirectory(request.UploadPath);

                var fileName = Path.GetRandomFileName() + Path.GetExtension(request.Avatar.FileName).ToLower();

                using var stream = new FileStream(Path.Combine(request.UploadPath, fileName), FileMode.Create);
                await request.Avatar.CopyToAsync(stream);

                if (!string.IsNullOrEmpty(item.Avatar))
                {
                    if (File.Exists(Path.Combine(request.UploadPath, item.Avatar)))
                        File.Delete(Path.Combine(request.UploadPath, item.Avatar));
                }

                item.Avatar = fileName;
            }

            item.Title = request.Title;

            _messageRoomUserRepository.DeleteRange(item.MessageRoom.MessageRoomUsers_MessageRoomId);

            foreach (var user in request.SelectedUserIds)
            {
                _messageRoomUserRepository.Add(new Models.Message.MessageRoomUser
                {
                    MessageRoomId = item.MessageRoomId,
                    UserId = user
                });
            }

            _repository.Update(item);
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
