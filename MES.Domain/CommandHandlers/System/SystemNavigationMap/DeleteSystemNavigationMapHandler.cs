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
    public class DeleteSystemNavigationMapHandler : IRequestHandler<DeleteSystemNavigationMapCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemNavigationMapRepository _repository;

        public DeleteSystemNavigationMapHandler(IPresentationNotifier notifier, ISystemNavigationMapRepository repository)
        {
            _notifier = notifier;
            _repository = repository;
        }
        public async Task<List<PresentationNotifierModel>> Handle(DeleteSystemNavigationMapCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Delete(item);

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
