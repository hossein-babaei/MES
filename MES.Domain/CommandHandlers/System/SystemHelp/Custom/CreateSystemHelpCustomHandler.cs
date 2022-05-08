using MediatR;
using MES.Application.Library.Messages;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemHelp.Custom;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemHelp.Custom
{
    public class CreateSystemHelpCustomHandler : IRequestHandler<CreateSystemHelpCustomCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemHelpRepository _repository;

        public CreateSystemHelpCustomHandler(IPresentationNotifier notifier, ISystemHelpRepository repository)
        {
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemHelpCustomCommand request, CancellationToken cancellationToken)
        {
            var lastItem = await _repository.Get().SingleOrDefaultAsync(a => a.SystemTranslateId.Equals(request.SystemTranslateId) && !a.ValidTo.HasValue);
            if (lastItem != null)
            {
                if (lastItem.Content.Equals(request.Content))
                {
                    _notifier.RaiseError("Error", ErrorMessage.ItemDuplicate, new List<string> { "Content" });
                    return await Task.FromResult(_notifier.GetAll());
                }

                lastItem.ValidTo = DateTime.Now;
                _repository.Update(lastItem);
            }

            _repository.Add(new Models.SystemHelp 
            {
                Content = request.Content,
                SystemTranslateId = request.SystemTranslateId,
                UserId = request.UserId,
                ValidFrom = DateTime.Now
            });

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
