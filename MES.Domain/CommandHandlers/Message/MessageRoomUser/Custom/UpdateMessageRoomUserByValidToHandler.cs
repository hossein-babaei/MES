using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Message.MessageRoomUser.Custom;
using MES.Domain.Interfaces.Message;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Message.MessageRoomUser.Custom
{
    public class UpdateMessageRoomUserByValidToHandler : IRequestHandler<UpdateMessageRoomUserByValidToCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly IMessageRoomUserRepository _repository;

        public UpdateMessageRoomUserByValidToHandler(IPresentationNotifier notifier, IMessageRoomUserRepository repository)
        {
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(UpdateMessageRoomUserByValidToCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().FirstOrDefaultAsync(a => a.RowId.Equals(request.RowId));

            if (item is null)
            {
                _notifier.RaiseError("Error", Application.Library.Messages.ErrorMessage.ItemNotFound);
                return await Task.FromResult(_notifier.GetAll());
            }

            item.ValidTo = DateTime.Now;
            _repository.Update(item);
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
