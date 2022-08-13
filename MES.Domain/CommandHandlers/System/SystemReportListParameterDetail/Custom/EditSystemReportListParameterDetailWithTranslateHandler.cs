using AutoMapper;
using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemReportListParameterDetail.Custom;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemReportListParameterDetail.Custom
{
    public class EditSystemReportListParameterDetailWithTranslateHandler : IRequestHandler<EditSystemReportListParameterDetailWithTranslateCommand, List<PresentationNotifierModel>>
    {
        private readonly IMapper _mapper;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemReportListParameterDetailRepository _repository;
        private readonly ISystemTranslateRepository _translateRepository;
        private readonly ISystemLanguageRepository _languageRepository;

        public EditSystemReportListParameterDetailWithTranslateHandler(IMapper mapper, IPresentationNotifier notifier, ISystemReportListParameterDetailRepository repository, ISystemTranslateRepository translateRepository, ISystemLanguageRepository languageRepository)
        {
            _mapper = mapper;
            _notifier = notifier;
            _repository = repository;
            _translateRepository = translateRepository;
            _languageRepository = languageRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemReportListParameterDetailWithTranslateCommand request, CancellationToken cancellationToken)
        {
            var item = await _repository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));

            if (request.ListKey != item.ListKey)
            {
                var currentTranslates = await _translateRepository.Get(a => a.Key.Equals(item.ListKey) && a.Type == SystemTranslateTypes.ViewsAndContents).ToListAsync();
                _translateRepository.DeleteRange(currentTranslates);

                var possibleTranslates = await _translateRepository.Get().AsNoTracking().Where(a => a.Key.Equals(request.ListKey) || a.Key.EndsWith($"**{request.ListKey}")).ToListAsync();
                var languages = await _languageRepository.Get().Where(a => a.IsActive).AsNoTracking().ToListAsync();
                long currentLanguageId = languages.Where(a => a.Name.Equals(CultureInfo.CurrentCulture.Name)).Select(a => a.Id).Single();

                foreach (var language in languages)
                    if (!await _translateRepository.Get().AnyAsync(a => a.Key == request.ListKey && a.LanguageId == language.Id && a.Type == SystemTranslateTypes.ViewsAndContents))
                    {
                        var possibleTranslate = possibleTranslates.FirstOrDefault(a => a.LanguageId.Equals(currentLanguageId));

                        var translateItem = new Models.SystemTranslate
                        {
                            Key = request.ListKey,
                            Value = possibleTranslate is not null ? possibleTranslate.Value : currentLanguageId == language.Id ? request.ListKey : "",
                            LanguageId = language.Id,
                            Type = SystemTranslateTypes.ViewsAndContents,
                            SystemType = SystemTranslateSystemTypes.ViewsAndContents
                        };
                        _translateRepository.Add(translateItem);
                    }
            }

            if (request.ListValue != item.ListValue)
            {
                var currentTranslates = await _translateRepository.Get(a => a.Key.Equals(item.ListValue) && a.Type == SystemTranslateTypes.ViewsAndContents).ToListAsync();
                _translateRepository.DeleteRange(currentTranslates);

                var possibleTranslates = await _translateRepository.Get().AsNoTracking().Where(a => a.Key.Equals(request.ListValue) || a.Key.EndsWith($"**{request.ListValue}")).ToListAsync();
                var languages = await _languageRepository.Get().Where(a => a.IsActive).AsNoTracking().ToListAsync();
                long currentLanguageId = languages.Where(a => a.Name.Equals(CultureInfo.CurrentCulture.Name)).Select(a => a.Id).Single();

                foreach (var language in languages)
                    if (!await _translateRepository.Get().AnyAsync(a => a.Key == request.ListValue && a.LanguageId == language.Id && a.Type == SystemTranslateTypes.ViewsAndContents))
                    {
                        var possibleTranslate = possibleTranslates.FirstOrDefault(a => a.LanguageId.Equals(currentLanguageId));

                        var translateItem = new Models.SystemTranslate
                        {
                            Key = request.ListValue,
                            Value = possibleTranslate is not null ? possibleTranslate.Value : currentLanguageId == language.Id ? request.ListValue : "",
                            LanguageId = language.Id,
                            Type = SystemTranslateTypes.ViewsAndContents,
                            SystemType = SystemTranslateSystemTypes.ViewsAndContents
                        };
                        _translateRepository.Add(translateItem);
                    }
            }

            _repository.Update((Models.System.SystemReportListParameterDetail)_mapper.Map(request, item, typeof(EditSystemReportListParameterDetailWithTranslateCommand), typeof(Models.System.SystemReportListParameterDetail)));

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
