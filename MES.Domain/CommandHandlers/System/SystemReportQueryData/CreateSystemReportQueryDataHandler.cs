using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReportQueryData;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReportQueryData
{
    public class CreateSystemReportQueryDataHandler : IRequestHandler<CreateSystemReportQueryDataCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportQueryDataRepository _repository;

        public CreateSystemReportQueryDataHandler(IMapper mapper, IPresentationNotifier notifier, ISystemReportQueryDataRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemReportQueryDataCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.System.SystemReportQueryData>(request));
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
