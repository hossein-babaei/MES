using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemNavigationMapIconGallery;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemNavigationMapIconGallery
{
    public class CreateSystemNavigationMapIconGalleryHandler : IRequestHandler<CreateSystemNavigationMapIconGalleryCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemNavigationMapIconGalleryRepository _repository;

        public CreateSystemNavigationMapIconGalleryHandler(IMapper mapper, IPresentationNotifier notifier, ISystemNavigationMapIconGalleryRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemNavigationMapIconGalleryCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemNavigationMapIconGallery>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
