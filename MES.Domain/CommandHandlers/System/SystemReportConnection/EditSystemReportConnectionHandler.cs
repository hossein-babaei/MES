using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReportConnection;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReportConnection
{
    public class EditSystemReportConnectionHandler : IRequestHandler<EditSystemReportConnectionCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _autoMapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportConnectionRepository _repository;

        public EditSystemReportConnectionHandler(IMapper autoMapper, IPresentationNotifier notifier, ISystemReportConnectionRepository repository)
        {
            _autoMapper = autoMapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemReportConnectionCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.System.SystemReportConnection)_autoMapper.Map(request, item, typeof(EditSystemReportConnectionCommand), typeof(Models.System.SystemReportConnection)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
