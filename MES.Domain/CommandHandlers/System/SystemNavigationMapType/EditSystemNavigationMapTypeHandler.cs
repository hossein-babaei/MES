using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemNavigationMapType;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemNavigationMapType
{
    public class EditSystemNavigationMapTypeHandler : IRequestHandler<EditSystemNavigationMapTypeCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _autoMapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemNavigationMapTypeRepository _repository;

        public EditSystemNavigationMapTypeHandler(IMapper autoMapper, IPresentationNotifier notifier, ISystemNavigationMapTypeRepository repository)
        {
            _autoMapper = autoMapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemNavigationMapTypeCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SystemNavigationMapType)_autoMapper.Map(request, item, typeof(EditSystemNavigationMapTypeCommand), typeof(Models.SystemNavigationMapType)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
