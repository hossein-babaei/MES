using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.SupportTicketing.SupportTicketingRoom;
using MES.Domain.Interfaces.SupportTicketing;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingRoom
{
    public class EditSupportTicketingRoomHandler : IRequestHandler<EditSupportTicketingRoomCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISupportTicketingRoomRepository _repository;

        public EditSupportTicketingRoomHandler(IMapper mapper, IPresentationNotifier notifier, ISupportTicketingRoomRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSupportTicketingRoomCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SupportTicketingRoom)_mapper.Map(request, item, typeof(EditSupportTicketingRoomCommand), typeof(Models.SupportTicketingRoom)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
