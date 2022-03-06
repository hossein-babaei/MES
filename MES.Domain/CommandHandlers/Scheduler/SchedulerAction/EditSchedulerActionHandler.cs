using AutoMapper;
using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.Scheduler.SchedulerAction;
using MES.Domain.Interfaces.Scheduler;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Scheduler.SchedulerAction
{
    public class EditSchedulerActionHandler : IRequestHandler<EditSchedulerActionCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISchedulerActionRepository _repository;

        public EditSchedulerActionHandler(IMapper mapper, IPresentationNotifier notifier, ISchedulerActionRepository repository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSchedulerActionCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));
            _repository.Update((Models.Scheduler.SchedulerAction)_mapper.Map(request, item, typeof(EditSchedulerActionCommand), typeof(Models.Scheduler.SchedulerAction)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
