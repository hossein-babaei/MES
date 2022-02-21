using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemNavigationMap;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemNavigationMap
{
    public class EditSystemNavigationMapHandler : IRequestHandler<EditSystemNavigationMapCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _autoMapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemNavigationMapRepository _repository;

        public EditSystemNavigationMapHandler(IMapper autoMapper, IPresentationNotifier notifier, ISystemNavigationMapRepository repository)
        {
            _autoMapper = autoMapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemNavigationMapCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SystemNavigationMap)_autoMapper.Map(request, item, typeof(EditSystemNavigationMapCommand), typeof(Models.SystemNavigationMap)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
