using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSecurityRolePermissionType.Custom;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemSecurityRolePermissionType.Custom
{
    public class EditRolePermissionsHandler : IRequestHandler<EditRolePermissionsCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSecurityRolePermissionTypeRepository _repository;

        public EditRolePermissionsHandler(IPresentationNotifier notifier, ISystemSecurityRolePermissionTypeRepository repository)
        {
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditRolePermissionsCommand request, CancellationToken cancellationToken)
        {
            foreach (var type in request.PermissionTypes)
                _repository.Add(new Models.SystemSecurityRolePermissionType
                {
                    RolePermissionId = request.Id,
                    Type = type
                });

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
