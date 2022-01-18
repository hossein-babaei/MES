using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSubModule;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemSubModule
{
    public class DeleteSystemSubModuleHandler : IRequestHandler<DeleteSystemSubModuleCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSubModuleRepository _repository;

        public DeleteSystemSubModuleHandler(IPresentationNotifier notifier, ISystemSubModuleRepository repository)
        {
            _notifier = notifier;
            _repository = repository;
        }
        public async Task<List<PresentationNotifierModel>> Handle(DeleteSystemSubModuleCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Delete(item);

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
