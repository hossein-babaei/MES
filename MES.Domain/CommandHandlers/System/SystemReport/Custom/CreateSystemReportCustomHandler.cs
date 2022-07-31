using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReport.Custom;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReport.Custom
{
    public class CreateSystemReportCustomHandler : IRequestHandler<CreateSystemReportCustomCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportRepository _repository;

        public CreateSystemReportCustomHandler(IMapper mapper, IPresentationNotifier notifier, ISystemReportRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemReportCustomCommand request, CancellationToken cancellationToken)
        {
            var item = new Models.System.SystemReport
            {
                ReportDataType = request.ReportDataType,
                ReportType = request.ReportType,
                Title = request.Title,
                SystemReportConnectionId = request.SystemReportConnectionId,
                SystemReportQueryDataId = request.SystemReportQueryDataId,
                SystemReportDataParameters_SystemReportId = new List<Models.System.SystemReportDataParameter>()
            };
            foreach (var parameter in request.Parameters)
            {
                item.SystemReportDataParameters_SystemReportId.Add(new Models.System.SystemReportDataParameter
                {
                    SystemReport = item,
                    SystemReportParameterId = parameter.SystemReportParameterId,
                    DefaultValue = parameter.DefaultValue,
                    FilterColumn = parameter.FilterColumn,
                    FilterOperator = parameter.FilterOperator,
                    Sequence = parameter.Sequence,
                    SystemicValueId = parameter.SystemicValueId.HasValue ? parameter.SystemicValueId.Value : null,
                    SystemicValueVisibility = parameter.SystemicValueVisibility
                });
            }

            _repository.Add(item);
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
