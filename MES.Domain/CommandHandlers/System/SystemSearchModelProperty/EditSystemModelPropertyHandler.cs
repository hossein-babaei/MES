using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSearchModelProperty;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemSearchModelProperty
{
    public class EditSystemSearchModelPropertyHandler : IRequestHandler<EditSystemSearchModelPropertyCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSearchModelPropertyRepository _repository;

        public EditSystemSearchModelPropertyHandler(IMapper mapper, IPresentationNotifier notifier, ISystemSearchModelPropertyRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemSearchModelPropertyCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.System.SystemSearchModelProperty)_mapper.Map(request, item, typeof(EditSystemSearchModelPropertyCommand), typeof(Models.System.SystemSearchModelProperty)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
