using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSecurityUserPermissionType;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemSecurityUserPermissionType
{
    public class EditSystemSecurityUserPermissionTypeHandler : IRequestHandler<EditSystemSecurityUserPermissionTypeCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSecurityUserPermissionTypeRepository _repository;

        public EditSystemSecurityUserPermissionTypeHandler(IMapper mapper, IPresentationNotifier notifier, ISystemSecurityUserPermissionTypeRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemSecurityUserPermissionTypeCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SystemSecurityUserPermissionType)_mapper.Map(request, item, typeof(EditSystemSecurityUserPermissionTypeCommand), typeof(Models.SystemSecurityUserPermissionType)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
