using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemNavigationMapIconGallery;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemNavigationMapIconGallery
{
    public class EditSystemNavigationMapIconGalleryHandler : IRequestHandler<EditSystemNavigationMapIconGalleryCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _autoMapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemNavigationMapIconGalleryRepository _repository;

        public EditSystemNavigationMapIconGalleryHandler(IMapper autoMapper, IPresentationNotifier notifier, ISystemNavigationMapIconGalleryRepository repository)
        {
            _autoMapper = autoMapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemNavigationMapIconGalleryCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SystemNavigationMapIconGallery)_autoMapper.Map(request, item, typeof(EditSystemNavigationMapIconGalleryCommand), typeof(Models.SystemNavigationMapIconGallery)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
