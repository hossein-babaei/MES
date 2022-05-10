using MediatR;
using MES.Application.Library.Messages;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemTranslate.Custom;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemTranslate.Custom
{
    public class EditMassTranslationHandler : IRequestHandler<EditMassTranslationCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemTranslateRepository _systemTranslateRepository;

        public EditMassTranslationHandler(IPresentationNotifier notifier, ISystemTranslateRepository systemTranslateRepository)
        {
            _notifier = notifier;
            _systemTranslateRepository = systemTranslateRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditMassTranslationCommand request, CancellationToken cancellationToken)
        {
            var previousItem = await _systemTranslateRepository.Get().AsNoTracking().SingleOrDefaultAsync(a => a.RowId.Equals(request.RowId));
            if (previousItem is null)
            {
                _notifier.RaiseError("Error", ErrorMessage.ItemNotFound);
                return await Task.FromResult(_notifier.GetAll());
            }

            var data = await _systemTranslateRepository.Get().AsNoTracking()
                .Where(a => a.Key.Contains($"**{previousItem.Key}") || a.Key.Equals(previousItem.Key) && a.LanguageId.Equals(previousItem.LanguageId)).ToListAsync();

            foreach (var item in data)
            {
                if (item.Key.Contains("**"))
                {
                    item.Key = item.Key.Remove(item.Key.IndexOf("**") + 2);
                    item.Key += request.Key;
                }
                else
                    item.Key = request.Key;

                item.Value = request.Value;

                _systemTranslateRepository.Update(item);
            }

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
