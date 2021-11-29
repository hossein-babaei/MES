using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemRole;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemRole
{
    public class CreateSystemRoleHandler : IRequestHandler<CreateSystemRoleCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemRoleRepository _repository;

        public CreateSystemRoleHandler(IMapper mapper, IPresentationNotifier notifier, ISystemRoleRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemRoleCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<ApplicationRole>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
