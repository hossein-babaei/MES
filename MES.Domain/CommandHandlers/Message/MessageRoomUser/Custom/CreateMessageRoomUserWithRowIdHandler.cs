using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Message.MessageRoomUser.Custom;
using MES.Domain.Interfaces.Message;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Message.MessageRoomUser.Custom
{
    public class CreateMessageRoomUserWithRowIdHandler : IRequestHandler<CreateMessageRoomUserWithRowIdCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _presentationNotifier;
        private readonly IMessageRoomUserRepository _repository;

        public CreateMessageRoomUserWithRowIdHandler(IPresentationNotifier presentationNotifier, IMessageRoomUserRepository repository)
        {
            _presentationNotifier = presentationNotifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateMessageRoomUserWithRowIdCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(new Models.Message.MessageRoomUser
            {
                MessageRoomId = request.MessageGroupId,
                UserId = request.UserId,
                RowId = request.RowId
            });
            return await Task.FromResult(_presentationNotifier.GetAll());
        }
    }
}
