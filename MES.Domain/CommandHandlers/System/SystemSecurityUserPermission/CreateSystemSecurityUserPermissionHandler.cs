using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSecurityUserPermission;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;


namespace MES.Domain.CommandHandlers.System.SystemSecurityUserPermission
{
    public class CreateSystemSecurityUserPermissionHandler : IRequestHandler<CreateSystemSecurityUserPermissionCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSecurityUserPermissionRepository _repository;

        public CreateSystemSecurityUserPermissionHandler(IMapper mapper, IPresentationNotifier notifier, ISystemSecurityUserPermissionRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemSecurityUserPermissionCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemSecurityUserPermission>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
