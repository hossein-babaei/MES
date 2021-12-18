using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemEnumValue;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemEnumValue
{
    public class CreateSystemEnumValueHandler : IRequestHandler<CreateSystemEnumValueCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemEnumValueRepository _repository;

        public CreateSystemEnumValueHandler(IMapper mapper, IPresentationNotifier notifier, ISystemEnumValueRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemEnumValueCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.SystemEnumValue>(request));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
