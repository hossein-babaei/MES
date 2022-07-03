using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.Messages;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.System.SystemNavigationMap.Custom;
using MES.Domain.Interfaces.Helpers;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemNavigationMap.Custom
{
    public class CreateSystemNavigationMapCustomHandler : IRequestHandler<CreateSystemNavigationMapCustomCommand, List<PresentationNotifierModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemNavigationMapRepository _repository;
        private readonly ISystemLanguageRepository _languageRepository;
        private readonly ISystemTranslateRepository _translateRepository;
        private readonly ISystemRouteRepository _routeRepository;
        private readonly IExecuteSqlRawAsyncRepository _executeSqlRawAsync;

        public CreateSystemNavigationMapCustomHandler(IUnitOfWork unitOfWork, IPresentationNotifier notifier, ISystemNavigationMapRepository repository, ISystemLanguageRepository languageRepository, ISystemTranslateRepository translateRepository, ISystemRouteRepository routeRepository, IExecuteSqlRawAsyncRepository executeSqlRawAsync)
        {
            _unitOfWork = unitOfWork;
            _notifier = notifier;
            _repository = repository;
            _languageRepository = languageRepository;
            _translateRepository = translateRepository;
            _routeRepository = routeRepository;
            _executeSqlRawAsync = executeSqlRawAsync;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemNavigationMapCustomCommand request, CancellationToken cancellationToken)
        {
            if (request.Type.Equals(NavigationMapTypes.Function))
            {
                var route = await _routeRepository.Get().AsNoTracking().Where(a => a.FunctionId.HasValue && a.FunctionId.Value.Equals(request.FunctionId) && a.Type.Equals(request.FunctionRouteType) && a.RowId.Equals(request.FunctionRouteRowId)).OrderBy(a => a.Type).FirstOrDefaultAsync();
                if (route == null)
                {
                    _notifier.RaiseError("Error", ErrorMessage.FunctionHasNoRoute);
                    return await Task.FromResult(_notifier.GetAll());
                }

                request.Url = $"{request.Url}{request.FunctionRouteQueryString}";
            }

            var nMap = new Models.SystemNavigationMap
            {
                FunctionId = request.FunctionId,
                ParentId = request.ParentId,
                Sequence = request.Sequence,
                Title = request.Title,
                TypeId = request.TypeId,
                Url = request.Url,
                IsChild = request.IsChild,
                Type = request.Type,
                Icon = request.Icon,
                RouteId = request.Type.Equals(NavigationMapTypes.Function) ? await _routeRepository.Get().Where(a => a.RowId.Equals(request.FunctionRouteRowId)).Select(a => a.Id).FirstAsync() : null
            };

            _repository.Add(nMap);

            //translation section
            var languages = await _languageRepository.Get().AsNoTracking().Where(a => a.IsActive).ToListAsync();
            var currentLanguageId = languages.Single(a => a.Name.Equals(request.Culture)).Id;

            var availableTranslations = await _translateRepository.Get().AsNoTracking().Where(a => a.Key.Equals(request.Title) &&
            a.Type.Equals(SystemTranslateTypes.NavigationMap)).Select(a => a.LanguageId).ToListAsync();
            foreach (var item in languages)
            {
                if (!availableTranslations.Contains(item.Id))
                {
                    if (item.Id.Equals(currentLanguageId))
                    {
                        _translateRepository.Add(new Models.SystemTranslate
                        {
                            Key = request.Title,
                            Value = request.TranslatedTitle,
                            Type = SystemTranslateTypes.NavigationMap,
                            SystemType = SystemTranslateSystemTypes.NavigationMap,
                            LanguageId = currentLanguageId
                        });
                    }
                    else
                    {
                        _translateRepository.Add(new Models.SystemTranslate
                        {
                            Key = request.Title,
                            Value = request.Title,
                            Type = SystemTranslateTypes.NavigationMap,
                            SystemType = SystemTranslateSystemTypes.NavigationMap,
                            LanguageId = item.Id
                        });
                    }
                }
                else
                {
                    if (item.Id.Equals(currentLanguageId))
                    {
                        var translationRow = _translateRepository.Get().AsNoTracking().Where(a => a.Key.Equals(request.Title) &&
                                (a.Type.Equals(SystemTranslateTypes.NavigationMap))).FirstOrDefault();

                        translationRow.Value = request.TranslatedTitle;
                        _translateRepository.Update(translationRow);
                    }
                }
            }

            try
            {
                await _unitOfWork.CommitAsync();

                await _executeSqlRawAsync.CreateNavigationMapTreeId(nMap.Id);
            }
            catch (global::System.Exception ex)
            {
                throw new global::System.Exception(ex.Message, ex.InnerException);
            }
            //end of translation section
            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
