using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Message.MessageGroup;
using MES.Domain.Interfaces.Message;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Message.MessageGroup
{
    public class DeleteMessageGroupHandler : IRequestHandler<DeleteMessageGroupCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly IMessageGroupRepository _repository;

        public DeleteMessageGroupHandler(IPresentationNotifier notifier, IMessageGroupRepository repository)
        {
            _notifier = notifier;
            _repository = repository;
        }
        public async Task<List<PresentationNotifierModel>> Handle(DeleteMessageGroupCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Delete(item);

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
