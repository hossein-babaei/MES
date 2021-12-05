using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemSecurityUserPermission;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;


namespace MES.Domain.CommandHandlers.System.SystemSecurityUserPermission
{
    public class EditSystemSecurityUserPermissionHandler : IRequestHandler<EditSystemSecurityUserPermissionCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemSecurityUserPermissionRepository _repository;

        public EditSystemSecurityUserPermissionHandler(IMapper mapper, IPresentationNotifier notifier, ISystemSecurityUserPermissionRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemSecurityUserPermissionCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.SystemSecurityUserPermission)_mapper.Map(request, item, typeof(EditSystemSecurityUserPermissionCommand), typeof(Models.SystemSecurityUserPermission)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
