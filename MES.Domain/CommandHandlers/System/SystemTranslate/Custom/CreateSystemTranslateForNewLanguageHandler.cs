using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.System.SystemTranslate.Custom;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemTranslate.Custom
{
    public class CreateSystemTranslateForNewLanguageHandler : IRequestHandler<CreateSystemTranslateForNewLanguageCommand, List<PresentationNotifierModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemLanguageRepository _systemLanguageRepository;
        private readonly ISystemTranslateRepository _systemTranslateRepository;

        public CreateSystemTranslateForNewLanguageHandler(IUnitOfWork unitOfWork, IPresentationNotifier notifier, ISystemLanguageRepository systemLanguageRepository, ISystemTranslateRepository systemTranslateRepository)
        {
            _unitOfWork = unitOfWork;
            _notifier = notifier;
            _systemLanguageRepository = systemLanguageRepository;
            _systemTranslateRepository = systemTranslateRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemTranslateForNewLanguageCommand request, CancellationToken cancellationToken)
        {
            var enTranslateList = await _systemTranslateRepository.Get().AsNoTracking().Where(a => a.LanguageId.Equals(
                _systemLanguageRepository.Get().AsNoTracking().Where(a => a.Name.Equals("en-US")).Select(a => a.Id).Single())
            ).ToListAsync();

            foreach (var t in enTranslateList)
            {
                _systemTranslateRepository.Add(new Models.SystemTranslate
                {
                    Key = t.Key,
                    LanguageId = request.LanguageId,
                    SystemType = t.SystemType,
                    Type = t.Type,
                    Value = t.Value
                });
            }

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
