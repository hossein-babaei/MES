using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemDatabaseView;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemDatabaseView
{
    public class CreateSystemDatabaseViewHandler : IRequestHandler<CreateSystemDatabaseViewCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemDatabaseViewRepository _repository;

        public CreateSystemDatabaseViewHandler(IMapper mapper, IPresentationNotifier notifier, ISystemDatabaseViewRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemDatabaseViewCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.System.SystemDatabaseView>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
