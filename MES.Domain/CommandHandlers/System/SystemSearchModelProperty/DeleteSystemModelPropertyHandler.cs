using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSearchModelProperty;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemSearchModelProperty
{
    public class DeleteSystemSearchModelPropertyHandler : IRequestHandler<DeleteSystemSearchModelPropertyCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSearchModelPropertyRepository _repository;

        public DeleteSystemSearchModelPropertyHandler(IPresentationNotifier notifier, ISystemSearchModelPropertyRepository repository)
        {
            _notifier = notifier;
            _repository = repository;
        }
        public async Task<List<PresentationNotifierModel>> Handle(DeleteSystemSearchModelPropertyCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Delete(item);

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
