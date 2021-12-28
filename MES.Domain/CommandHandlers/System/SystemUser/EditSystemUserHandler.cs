using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemUser;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemUser
{
    public class EditSystemUserHandler : IRequestHandler<EditSystemUserCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemUserRepository _repository;

        public EditSystemUserHandler(IMapper mapper, IPresentationNotifier notifier, ISystemUserRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemUserCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((ApplicationUser)_mapper.Map(request, item, typeof(EditSystemUserCommand), typeof(ApplicationUser)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
