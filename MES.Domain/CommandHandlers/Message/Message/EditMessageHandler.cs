using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Message.Message;
using MES.Domain.Interfaces.Message;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Message.Message
{
    public class EditMessageHandler : IRequestHandler<EditMessageCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IMessageRepository _repository;

        public EditMessageHandler(IMapper mapper, IPresentationNotifier notifier, IMessageRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditMessageCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.Message.Message)_mapper.Map(request, item, typeof(EditMessageCommand), typeof(Models.Message.Message)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
