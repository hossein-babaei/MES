using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReportDataParameterSystemicValue;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReportDataParameterSystemicValue
{
    public class CreateSystemReportDataParameterSystemicValueHandler : IRequestHandler<CreateSystemReportDataParameterSystemicValueCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportDataParameterSystemicValueRepository _repository;

        public CreateSystemReportDataParameterSystemicValueHandler(IMapper mapper, IPresentationNotifier notifier, ISystemReportDataParameterSystemicValueRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemReportDataParameterSystemicValueCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.System.SystemReportDataParameterSystemicValue>(request));
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
