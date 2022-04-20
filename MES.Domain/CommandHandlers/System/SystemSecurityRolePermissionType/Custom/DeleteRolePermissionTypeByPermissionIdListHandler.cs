using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSecurityRolePermissionType.Custom;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemSecurityRolePermissionType.Custom
{
    public class DeleteRolePermissionTypeByPermissionIdListHandler : IRequestHandler<DeleteRolePermissionTypeByPermissionIdListCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSecurityRolePermissionTypeRepository _repository;

        public DeleteRolePermissionTypeByPermissionIdListHandler(IPresentationNotifier notifier, ISystemSecurityRolePermissionTypeRepository repository)
        {
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(DeleteRolePermissionTypeByPermissionIdListCommand request, CancellationToken cancellationToken)
        {
            var items = await _repository.Get().Where(a => request.PermissionIds.Contains(a.RolePermissionId)).ToListAsync();

            if (items.Any())
                _repository.DeleteRange(items.AsEnumerable());

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
