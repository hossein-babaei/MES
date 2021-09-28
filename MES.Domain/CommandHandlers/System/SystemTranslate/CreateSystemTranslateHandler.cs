using MediatR;
using MES.Application.Library.Localizer;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Interfaces.System;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemTranslate
{
    public class CreateSystemTranslateHandler : IRequestHandler<CreateSystemTranslateCommand, List<PresentationNotifierModel>>
    {
        private readonly ILocalizer _localizer;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemTranslateRepository _repository;

        public CreateSystemTranslateHandler(ILocalizer localizer, IPresentationNotifier notifier, ISystemTranslateRepository repository)
        {
            _localizer = localizer;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemTranslateCommand request, CancellationToken cancellationToken)
        {
            _repository.Add(new Models.SystemTranslate
            {
                Key = request.Key,
                LanguageId = request.LanguageId,
                Type = request.Type,
                SystemType = request.SystemType,
                Value = request.Value
            });

            try
            {
                await _repository.Save();
                _notifier.RaiseSuccess(await _localizer.Translate(""), await _localizer.Translate(""));
            }
            catch (Exception)
            {
                _notifier.RaiseError(await _localizer.Translate(""), await _localizer.Translate(""));
            }
            
            return _notifier.GetAll();
        }
    }
}
