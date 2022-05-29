using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReportDataParameter;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReportDataParameter
{
    public class CreateSystemReportDataParameterHandler : IRequestHandler<CreateSystemReportDataParameterCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportDataParameterRepository _repository;

        public CreateSystemReportDataParameterHandler(IMapper mapper, IPresentationNotifier notifier, ISystemReportDataParameterRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemReportDataParameterCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(_mapper.Map<Models.System.SystemReportDataParameter>(request));
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
