using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemRole;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemRole
{
    public class EditSystemRoleHandler : IRequestHandler<EditSystemRoleCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemRoleRepository _repository;

        public EditSystemRoleHandler(IMapper mapper, IPresentationNotifier notifier, ISystemRoleRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemRoleCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((ApplicationRole)_mapper.Map(request, item, typeof(EditSystemRoleCommand), typeof(ApplicationRole)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
