using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemAttachment;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemAttachment
{
    public class DeleteSystemAttachmentHandler : IRequestHandler<DeleteSystemAttachmentCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemAttachmentRepository _repository;

        public DeleteSystemAttachmentHandler(IMapper mapper, IPresentationNotifier notifier, ISystemAttachmentRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(DeleteSystemAttachmentCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Delete((Models.System.SystemAttachment)_mapper.Map(request, item, typeof(EditSystemAttachmentCommand), typeof(Models.System.SystemAttachment)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
