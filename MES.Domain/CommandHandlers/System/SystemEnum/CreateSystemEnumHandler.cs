using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemEnum;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemEnum
{
    public class CreateSystemEnumHandler : IRequestHandler<CreateSystemEnumCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemEnumRepository _repository;

        public CreateSystemEnumHandler(IMapper mapper, IPresentationNotifier notifier, ISystemEnumRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemEnumCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemEnum>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
