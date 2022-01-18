using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSubModule;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemSubModule
{
    public class EditSystemSubModuleHandler : IRequestHandler<EditSystemSubModuleCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _autoMapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSubModuleRepository _repository;

        public EditSystemSubModuleHandler(IMapper autoMapper, IPresentationNotifier notifier, ISystemSubModuleRepository repository)
        {
            _autoMapper = autoMapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemSubModuleCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SystemSubModule)_autoMapper.Map(request, item, typeof(EditSystemSubModuleCommand), typeof(Models.SystemSubModule)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
