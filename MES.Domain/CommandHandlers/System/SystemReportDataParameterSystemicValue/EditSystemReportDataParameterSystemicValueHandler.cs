using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReportDataParameterSystemicValue;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReportDataParameterSystemicValue
{
    public class EditSystemReportDataParameterSystemicValueHandler : IRequestHandler<EditSystemReportDataParameterSystemicValueCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _autoMapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportDataParameterSystemicValueRepository _repository;

        public EditSystemReportDataParameterSystemicValueHandler(IMapper autoMapper, IPresentationNotifier notifier, ISystemReportDataParameterSystemicValueRepository repository)
        {
            _autoMapper = autoMapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemReportDataParameterSystemicValueCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.System.SystemReportDataParameterSystemicValue)_autoMapper.Map(request, item, typeof(EditSystemReportDataParameterSystemicValueCommand), typeof(Models.System.SystemReportDataParameterSystemicValue)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
