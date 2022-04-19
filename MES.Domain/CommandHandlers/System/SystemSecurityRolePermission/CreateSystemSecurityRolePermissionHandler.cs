using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSecurityRolePermission;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;


namespace MES.Domain.CommandHandlers.System.SystemSecurityRolePermission
{
    public class CreateSystemSecurityRolePermissionHandler : IRequestHandler<CreateSystemSecurityRolePermissionCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSecurityRolePermissionRepository _repository;

        public CreateSystemSecurityRolePermissionHandler(IMapper mapper, IPresentationNotifier notifier, ISystemSecurityRolePermissionRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemSecurityRolePermissionCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemSecurityRolePermission>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
