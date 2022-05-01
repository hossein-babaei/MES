using MediatR;
using MES.Application.Library.Messages;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.System.SystemNavigationMap.Custom;
using MES.Domain.Interfaces.Helpers;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemNavigationMap.Custom
{
    public class DeleteSystemNavigationMapCustomHandler : IRequestHandler<DeleteSystemNavigationMapCustomCommand, List<PresentationNotifierModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemNavigationMapRepository _repository;
        private readonly IExecuteSqlRawAsyncRepository _executeSqlRaw;

        public DeleteSystemNavigationMapCustomHandler(IUnitOfWork unitOfWork, IPresentationNotifier notifier, ISystemNavigationMapRepository repository, IExecuteSqlRawAsyncRepository executeSqlRaw)
        {
            _unitOfWork = unitOfWork;
            _notifier = notifier;
            _repository = repository;
            _executeSqlRaw = executeSqlRaw;
        }

        public async Task<List<PresentationNotifierModel>> Handle(DeleteSystemNavigationMapCustomCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().SingleOrDefaultAsync(a => a.Id.Equals(request.Id));
            if (item == null)
            {
                _notifier.RaiseError("Error", ErrorMessage.ItemNotFound);
                return await Task.FromResult(_notifier.GetAll());
            }

            var thisBranch = await _repository.Get().Where(a => a.TreeId.IsDescendantOf(item.TreeId)).ToListAsync();
            _repository.DeleteRange(thisBranch.AsEnumerable());

            try
            {
                await _unitOfWork.CommitAsync();

                await _executeSqlRaw.CreateNavigationMapTreeId(item.TreeId.ToString());
            }
            catch (global::System.Exception ex)
            {
                throw new global::System.Exception(ex.Message, ex.InnerException);
            }
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
