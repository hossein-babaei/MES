using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Message.MessageRoom;
using MES.Domain.Interfaces.Message;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Message.MessageRoom
{
    public class EditMessageRoomHandler : IRequestHandler<EditMessageRoomCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IMessageRoomRepository _repository;

        public EditMessageRoomHandler(IMapper mapper, IPresentationNotifier notifier, IMessageRoomRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditMessageRoomCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.Message.MessageRoom)_mapper.Map(request, item, typeof(EditMessageRoomCommand), typeof(Models.Message.MessageRoom)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
