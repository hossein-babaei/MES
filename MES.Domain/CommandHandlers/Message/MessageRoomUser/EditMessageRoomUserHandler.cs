using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Message.MessageRoomUser;
using MES.Domain.Interfaces.Message;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Message.MessageRoomUser
{
    public class EditMessageRoomUserHandler : IRequestHandler<EditMessageRoomUserCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IMessageRoomUserRepository _repository;

        public EditMessageRoomUserHandler(IMapper mapper, IPresentationNotifier notifier, IMessageRoomUserRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditMessageRoomUserCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.Message.MessageRoomUser)_mapper.Map(request, item, typeof(EditMessageRoomUserCommand), typeof(Models.Message.MessageRoomUser)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
