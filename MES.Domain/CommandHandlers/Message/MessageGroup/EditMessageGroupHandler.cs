using AutoMapper;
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
    public class EditMessageGroupHandler : IRequestHandler<EditMessageGroupCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly IMessageGroupRepository _repository;

        public EditMessageGroupHandler(IMapper mapper, IPresentationNotifier notifier, IMessageGroupRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditMessageGroupCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.Message.MessageGroup)_mapper.Map(request, item, typeof(EditMessageGroupCommand), typeof(Models.Message.MessageGroup)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
