using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSecurityUserPermissionType;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemSecurityUserPermissionType
{
    public class CreateSystemSecurityUserPermissionTypeHandler : IRequestHandler<CreateSystemSecurityUserPermissionTypeCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSecurityUserPermissionTypeRepository _repository;

        public CreateSystemSecurityUserPermissionTypeHandler(IMapper mapper, IPresentationNotifier notifier, ISystemSecurityUserPermissionTypeRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemSecurityUserPermissionTypeCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemSecurityUserPermissionType>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
