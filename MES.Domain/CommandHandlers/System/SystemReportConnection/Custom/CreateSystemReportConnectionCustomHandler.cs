using AutoMapper;
using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.Helpers;
using MES.Application.Library.Messages;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReportConnection.Custom;
using MES.Domain.Interfaces.System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReportConnection.Custom
{
    public class CreateSystemReportConnectionCustomHandler : IRequestHandler<CreateSystemReportConnectionCustomCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportConnectionRepository _repository;

        public CreateSystemReportConnectionCustomHandler(IMapper mapper, IPresentationNotifier notifier, ISystemReportConnectionRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemReportConnectionCustomCommand request, CancellationToken cancellationToken)
        {
            bool connectionIsValid = false;
            switch (request.DatabaseType)
            {
                case SystemReportDatabaseType.Sql:
                    connectionIsValid = ConnectionStringValidator.Sql(request.ConnectionString);
                    break;
                case SystemReportDatabaseType.Mongo:
                    connectionIsValid = ConnectionStringValidator.Mongo(request.ConnectionString);
                    break;
                case SystemReportDatabaseType.Excel:
                    connectionIsValid = ConnectionStringValidator.Excel(request.ConnectionString);
                    break;
                default:
                    break;
            }

            if (connectionIsValid)
                _repository.Add(_mapper.Map<Models.System.SystemReportConnection>(request));
            else
                _notifier.RaiseError("Error", ErrorMessage.ConnectionStringIsNotValid);


            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
