using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemDatabaseView;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemDatabaseView
{
    public class EditSystemDatabaseViewHandler : IRequestHandler<EditSystemDatabaseViewCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemDatabaseViewRepository _repository;

        public EditSystemDatabaseViewHandler(IMapper mapper, IPresentationNotifier notifier, ISystemDatabaseViewRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemDatabaseViewCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.System.SystemDatabaseView)_mapper.Map(request, item, typeof(EditSystemDatabaseViewCommand), typeof(Models.System.SystemDatabaseView)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
