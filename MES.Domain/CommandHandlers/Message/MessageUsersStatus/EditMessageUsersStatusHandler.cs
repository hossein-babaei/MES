using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Message.MessageUsersStatus;
using MES.Domain.Interfaces.Message;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Message.MessageUsersStatus
{
    public class EditMessageUsersStatusHandler : IRequestHandler<EditMessageUsersStatusCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IMessageUsersStatusRepository _repository;

        public EditMessageUsersStatusHandler(IMapper mapper, IPresentationNotifier notifier, IMessageUsersStatusRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditMessageUsersStatusCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.Message.MessageUsersStatus)_mapper.Map(request, item, typeof(EditMessageUsersStatusCommand), typeof(Models.Message.MessageUsersStatus)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
