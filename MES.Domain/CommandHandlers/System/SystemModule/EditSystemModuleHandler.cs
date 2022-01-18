using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemModule;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemModule
{
    public class EditSystemModuleHandler : IRequestHandler<EditSystemModuleCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _autoMapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemModuleRepository _repository;

        public EditSystemModuleHandler(IMapper autoMapper, IPresentationNotifier notifier, ISystemModuleRepository repository)
        {
            _autoMapper = autoMapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemModuleCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SystemModule)_autoMapper.Map(request, item, typeof(EditSystemModuleCommand), typeof(Models.SystemModule)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
