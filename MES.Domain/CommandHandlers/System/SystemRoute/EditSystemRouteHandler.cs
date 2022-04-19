using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemRoute;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemRoute
{
    public class EditSystemRouteHandler : IRequestHandler<EditSystemRouteCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemRouteRepository _repository;

        public EditSystemRouteHandler(IMapper mapper, IPresentationNotifier notifier, ISystemRouteRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemRouteCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.RowId.Equals(request.RowId));
            _repository.Update((Models.SystemRoute)_mapper.Map(request, item, typeof(EditSystemRouteCommand), typeof(Models.SystemRoute)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
