using MediatR;
using MES.Application.Library.Messages;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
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
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemHelpRepository _repository;

        public CreateSystemHelpCustomHandler(IUnitOfWork unitOfWork, IPresentationNotifier notifier, ISystemHelpRepository repository)
        {
            _unitOfWork = unitOfWork;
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
                    _notifier.RaiseError("Error", string.Format(ErrorMessage.ItemDuplicate, "Content"));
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

            try
            {
                await _unitOfWork.CommitAsync();
            }
            catch (Exception)
            {
                throw;
            }
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
