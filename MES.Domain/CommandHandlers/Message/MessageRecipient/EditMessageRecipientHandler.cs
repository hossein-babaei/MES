using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Message.MessageRecipient;
using MES.Domain.Interfaces.Message;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Message.MessageRecipient
{
    public class EditMessageRecipientHandler : IRequestHandler<EditMessageRecipientCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IMessageRecipientRepository _repository;

        public EditMessageRecipientHandler(IMapper mapper, IPresentationNotifier notifier, IMessageRecipientRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditMessageRecipientCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.Message.MessageRecipient)_mapper.Map(request, item, typeof(EditMessageRecipientCommand), typeof(Models.Message.MessageRecipient)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
