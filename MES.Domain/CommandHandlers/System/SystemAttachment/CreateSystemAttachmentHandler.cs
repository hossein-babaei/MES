using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemAttachment;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemAttachment
{
    public class CreateSystemAttachmentHandler : IRequestHandler<CreateSystemAttachmentCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemAttachmentRepository _repository;

        public CreateSystemAttachmentHandler(IMapper mapper, IPresentationNotifier notifier, ISystemAttachmentRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemAttachmentCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.System.SystemAttachment>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
