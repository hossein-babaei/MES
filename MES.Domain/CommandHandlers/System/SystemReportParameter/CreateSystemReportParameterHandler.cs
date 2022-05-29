using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReportParameter;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReportParameter
{
    public class CreateSystemReportParameterHandler : IRequestHandler<CreateSystemReportParameterCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportParameterRepository _repository;

        public CreateSystemReportParameterHandler(IMapper mapper, IPresentationNotifier notifier, ISystemReportParameterRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemReportParameterCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.System.SystemReportParameter>(request));
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
