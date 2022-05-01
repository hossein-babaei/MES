using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.Messages;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.System.SystemNavigationMap.Custom;
using MES.Domain.Interfaces.Helpers;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemNavigationMap.Custom
{
    public class EditSystemNavigationMapCustomHandler : IRequestHandler<EditSystemNavigationMapCustomCommand, List<PresentationNotifierModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemNavigationMapRepository _repository;
        private readonly ISystemLanguageRepository _languageRepository;
        private readonly ISystemTranslateRepository _translateRepository;
        private readonly ISystemRouteRepository _routeRepository;
        private readonly IExecuteSqlRawAsyncRepository _executeSqlRawAsync;

        public EditSystemNavigationMapCustomHandler(IUnitOfWork unitOfWork, IPresentationNotifier notifier, ISystemNavigationMapRepository repository, ISystemLanguageRepository languageRepository, ISystemTranslateRepository translateRepository, ISystemRouteRepository routeRepository, IExecuteSqlRawAsyncRepository executeSqlRawAsync)
        {
            _unitOfWork = unitOfWork;
            _notifier = notifier;
            _repository = repository;
            _languageRepository = languageRepository;
            _translateRepository = translateRepository;
            _routeRepository = routeRepository;
            _executeSqlRawAsync = executeSqlRawAsync;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemNavigationMapCustomCommand request, CancellationToken cancellationToken)
        {
            if (await _repository.Get().AsNoTracking().AnyAsync(a => a.Sequence.Equals(request.Sequence) && a.ParentId.Equals(request.ParentId) && !a.Id.Equals(request.Id)))
            {
                var maxSeq = await _repository.Get().AsNoTracking().Where(a => a.ParentId.Equals(request.ParentId)).MaxAsync(a => a.Sequence);
                request.Sequence = maxSeq + 1;
            }

            var item = await _repository.Get().FirstOrDefaultAsync(a => a.Id.Equals(request.Id));

            //translate section
            var languageId = _languageRepository.Get().AsNoTracking().Single(a => a.Name.Equals(request.Culture)).Id;
            var translateInfo = await _translateRepository.Get()
                .SingleOrDefaultAsync(a => a.Key.Equals(item.Title) && a.Type.Equals(SystemTranslateTypes.NavigationMap) && a.LanguageId.Equals(languageId));

            if (translateInfo == null)
            {
                _translateRepository.Add(new Models.SystemTranslate
                {
                    Key = request.Title,
                    Value = request.TranslatedTitle,
                    Type = SystemTranslateTypes.NavigationMap,
                    SystemType = SystemTranslateSystemTypes.NavigationMap,
                    LanguageId = languageId
                });
            }
            else if (translateInfo.Value != request.TranslatedTitle || translateInfo.Key != request.Title)
            {
                if (!await _translateRepository.Get().AsNoTracking().AnyAsync(a => a.Key.Equals(request.Title) && a.Type.Equals(SystemTranslateTypes.NavigationMap) && a.LanguageId.Equals(languageId)))
                {
                    if (translateInfo.Value != request.TranslatedTitle)
                    {
                        translateInfo.Value = request.TranslatedTitle;
                        translateInfo.LastModifiedDateTime = DateTime.Now;
                    }
                    if (item.Title != request.Title)
                    {
                        translateInfo.Key = request.Title;
                        translateInfo.LastModifiedDateTime = DateTime.Now;
                    }
                    _translateRepository.Update(translateInfo);
                }
            }
            //end of translate section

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

            if ((item.Type.Equals(NavigationMapTypes.Url) || item.Type.Equals(NavigationMapTypes.Function)) && (request.Type != NavigationMapTypes.Url && request.Type != NavigationMapTypes.Function))
                item.Url = null;
            else
                item.Url = request.Url;

            item.Title = request.Title;
            item.Type = request.Type;
            item.ParentId = request.ParentId;
            item.Sequence = request.Sequence;
            item.Icon = request.Icon;
            item.RouteId = request.Type.Equals(NavigationMapTypes.Function) ? await _routeRepository.Get().Where(a => a.RowId.Equals(request.FunctionRouteRowId)).Select(a => a.Id).FirstAsync() : null;

            _repository.Update(item);

           

            try
            {
                await _unitOfWork.CommitAsync();

                await _executeSqlRawAsync.CreateNavigationMapTreeId(item.TreeId.ToString());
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
