using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.Extenstions;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSecurityUserPermissionType.Custom;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemSecurityUserPermissionType.Custom
{
    public class EditUserPermissionsHandler : IRequestHandler<EditUserPermissionsCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSecurityUserPermissionTypeRepository _repository;

        public EditUserPermissionsHandler(IPresentationNotifier notifier, ISystemSecurityUserPermissionTypeRepository repository)
        {
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditUserPermissionsCommand request, CancellationToken cancellationToken)
        {
            var items = await _repository.Get().Where(a => a.UserPermissionId.Equals(request.Id)).ToListAsync();

            if (items.Any())
                _repository.DeleteRange(items.AsEnumerable());

            var types = request.PermissionTypes.Split(',', StringSplitOptions.RemoveEmptyEntries);

            foreach (var type in types)
                _repository.Add(new Models.SystemSecurityUserPermissionType
                {
                    UserPermissionId = request.Id,
                    Type = type.GetEnumValue<SystemPermissionTypes>()
                });

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
