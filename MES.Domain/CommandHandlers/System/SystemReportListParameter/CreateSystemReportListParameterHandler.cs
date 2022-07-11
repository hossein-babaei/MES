using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReportListParameter;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReportListParameter
{
    public class CreateSystemReportListParameterHandler : IRequestHandler<CreateSystemReportListParameterCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportListParameterDetailRepository _repository;

        public CreateSystemReportListParameterHandler(IMapper mapper, IPresentationNotifier notifier, ISystemReportListParameterDetailRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemReportListParameterCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.System.SystemReportListParameterDetail>(request));
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
