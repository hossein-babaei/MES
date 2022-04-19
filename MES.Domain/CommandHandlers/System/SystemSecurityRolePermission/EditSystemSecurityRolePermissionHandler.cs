using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSecurityRolePermission;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;


namespace MES.Domain.CommandHandlers.System.SystemSecurityRolePermission
{
    public class EditSystemSecurityRolePermissionHandler : IRequestHandler<EditSystemSecurityRolePermissionCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSecurityRolePermissionRepository _repository;

        public EditSystemSecurityRolePermissionHandler(IMapper mapper, IPresentationNotifier notifier, ISystemSecurityRolePermissionRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemSecurityRolePermissionCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SystemSecurityRolePermission)_mapper.Map(request, item, typeof(EditSystemSecurityRolePermissionCommand), typeof(Models.SystemSecurityRolePermission)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
