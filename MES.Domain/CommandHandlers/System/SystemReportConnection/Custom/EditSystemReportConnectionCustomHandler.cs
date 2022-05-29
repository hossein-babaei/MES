using AutoMapper;
using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.Helpers;
using MES.Application.Library.Messages;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReportConnection.Custom;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReportConnection.Custom
{
    public class EditSystemReportConnectionCustomHandler : IRequestHandler<EditSystemReportConnectionCustomCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _autoMapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportConnectionRepository _repository;

        public EditSystemReportConnectionCustomHandler(IMapper autoMapper, IPresentationNotifier notifier, ISystemReportConnectionRepository repository)
        {
            _autoMapper = autoMapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemReportConnectionCustomCommand request, CancellationToken cancellationToken)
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
            {
                var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
                _repository.Update((Models.System.SystemReportConnection)_autoMapper.Map(request, item, typeof(EditSystemReportConnectionCustomCommand), typeof(Models.System.SystemReportConnection)));
            }
            else
                _notifier.RaiseError("Error", ErrorMessage.ConnectionStringIsNotValid);

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
