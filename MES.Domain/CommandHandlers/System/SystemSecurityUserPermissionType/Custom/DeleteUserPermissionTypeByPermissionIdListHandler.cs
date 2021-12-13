using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSecurityUserPermissionType.Custom;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemSecurityUserPermissionType.Custom
{
    public class DeleteUserPermissionTypeByPermissionIdListHandler : IRequestHandler<DeleteUserPermissionTypeByPermissionIdListCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSecurityUserPermissionTypeRepository _repository;

        public DeleteUserPermissionTypeByPermissionIdListHandler(IPresentationNotifier notifier, ISystemSecurityUserPermissionTypeRepository repository)
        {
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(DeleteUserPermissionTypeByPermissionIdListCommand request, CancellationToken cancellationToken)
        {
            var items = await _repository.Get().Where(a => request.PermissionIds.Contains(a.UserPermissionId)).ToListAsync();

            if (items.Any())
                _repository.DeleteRange(items.AsEnumerable());

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
