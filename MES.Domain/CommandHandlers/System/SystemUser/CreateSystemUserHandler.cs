using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemUser;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemUser
{
    public class CreateSystemUserHandler : IRequestHandler<CreateSystemUserCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemUserRepository _repository;

        public CreateSystemUserHandler(IMapper mapper, IPresentationNotifier notifier, ISystemUserRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemUserCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<ApplicationUser>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
