using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSecurityRolePermissionType;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemSecurityRolePermissionType
{
    public class CreateSystemSecurityRolePermissionTypeHandler : IRequestHandler<CreateSystemSecurityRolePermissionTypeCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSecurityRolePermissionTypeRepository _repository;

        public CreateSystemSecurityRolePermissionTypeHandler(IMapper mapper, IPresentationNotifier notifier, ISystemSecurityRolePermissionTypeRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemSecurityRolePermissionTypeCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemSecurityRolePermissionType>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
