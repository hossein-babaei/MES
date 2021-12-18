using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemEnumValue;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemEnumValue
{
    public class EditSystemEnumValueHandler : IRequestHandler<EditSystemEnumValueCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemEnumValueRepository _repository;

        public EditSystemEnumValueHandler(IPresentationNotifier notifier, ISystemEnumValueRepository repository)
        {
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemEnumValueCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update(item);

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
