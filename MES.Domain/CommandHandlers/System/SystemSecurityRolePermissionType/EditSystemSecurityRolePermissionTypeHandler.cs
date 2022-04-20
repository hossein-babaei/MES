using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSecurityRolePermissionType;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemSecurityRolePermissionType
{
    public class EditSystemSecurityRolePermissionTypeHandler : IRequestHandler<EditSystemSecurityRolePermissionTypeCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSecurityRolePermissionTypeRepository _repository;

        public EditSystemSecurityRolePermissionTypeHandler(IMapper mapper, IPresentationNotifier notifier, ISystemSecurityRolePermissionTypeRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemSecurityRolePermissionTypeCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SystemSecurityRolePermissionType)_mapper.Map(request, item, typeof(EditSystemSecurityRolePermissionTypeCommand), typeof(Models.SystemSecurityRolePermissionType)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
