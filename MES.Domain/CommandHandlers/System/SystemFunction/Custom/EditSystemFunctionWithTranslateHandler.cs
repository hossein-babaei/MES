using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.Messages;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.System.SystemFunction.Custom;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemFunction.Custom
{
    public class EditSystemFunctionWithTranslateHandler : IRequestHandler<EditSystemFunctionWithTranslateCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemRouteRepository _routeRepository;
        private readonly ISystemLanguageRepository _languageRepository;
        private readonly ISystemTranslateRepository _translateRepository;
        private readonly ISystemFunctionRepository _functionRepository;

        public EditSystemFunctionWithTranslateHandler(IPresentationNotifier notifier, ISystemRouteRepository routeRepository, ISystemLanguageRepository languageRepository, ISystemTranslateRepository translateRepository, ISystemFunctionRepository functionRepository)
        {
            _notifier = notifier;
            _routeRepository = routeRepository;
            _languageRepository = languageRepository;
            _translateRepository = translateRepository;
            _functionRepository = functionRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSystemFunctionWithTranslateCommand request, CancellationToken cancellationToken)
        {
            //checking route
            if (request.Routes.Length == 0)
            {
                _notifier.RaiseError("Error", string.Format(ErrorMessage.SelectAnItem, "Route"));
                return await Task.FromResult(_notifier.GetAll());
            }

            // checking duplicate code
            if (await _functionRepository.Get().AnyAsync(a => a.Code.Equals(request.Code) && !a.Id.Equals(request.Id)))
            {
                _notifier.RaiseError("Error", string.Format(ErrorMessage.ItemDuplicate, "Code"));
                return await Task.FromResult(_notifier.GetAll());
            }

            var item = await _functionRepository.Get().Include(a => a.SystemSecurityRoutes_FunctionId).FirstAsync(a => a.Id.Equals(request.Id));

            //translate section
            var languageId = _languageRepository.Get().AsNoTracking().Single(a => a.Name.Equals(request.Culture)).Id;
            var translateInfo = await _translateRepository.Get()
                .SingleOrDefaultAsync(a => a.Key.Equals(item.Name) && a.Type.Equals(SystemTranslateTypes.NavigationMap) && a.LanguageId.Equals(languageId));
            if (translateInfo == null)
            {
                _translateRepository.Add(new Models.SystemTranslate
                {
                    Key = request.Name,
                    Value = request.TranslatedName,
                    Type = SystemTranslateTypes.NavigationMap,
                    SystemType = SystemTranslateSystemTypes.NavigationMap,
                    LanguageId = languageId
                });
            }
            else if (translateInfo.Value != request.TranslatedName)
            {
                //if (!await db.SystemTranslate.AsNoTracking().AnyAsync(a => a.Key.Equals(request.Name) && a.Type.Equals((byte)SystemTranslateTypes.NavigationMap) && a.LanguageId.Equals(languageId)))
                //{
                if (translateInfo.Value != request.TranslatedName)
                {
                    translateInfo.Value = request.TranslatedName;
                    translateInfo.LastModifiedDateTime = DateTime.Now;
                }
                translateInfo.LastModifiedDateTime = DateTime.Now;
                if (item.Name != request.Name)
                {
                    translateInfo.Key = request.Name;
                    translateInfo.LastModifiedDateTime = DateTime.Now;
                }
                _translateRepository.Update(translateInfo);
                //}
            }
            if (request.TranslateNavigationMap)
            {
                translateInfo = await _translateRepository.Get()
                .SingleOrDefaultAsync(a => a.Key.Equals(item.Name) && a.Type.Equals(SystemTranslateTypes.NavigationMap) && a.LanguageId.Equals(languageId));

                if (translateInfo != null)
                {
                    translateInfo.Value = request.TranslatedName;
                    translateInfo.LastModifiedDateTime = DateTime.Now;
                    _translateRepository.Update(translateInfo);
                }
            }
            //end of translate section

            item.Code = request.Code;
            item.LastModifiedDate = DateTime.Now;
            item.Name = request.Name;
            item.Predecessor = request.Predecessor;
            item.SubModuleId = request.SubModuleId;
            item.TableId = request.TableId;
            item.TableName = request.TableName;

            _functionRepository.Update(item);

            //routes
            var routes = item.SystemSecurityRoutes_FunctionId;
            var deletedRoutes = routes.Where(a => !request.Routes.Contains(a.Id));
            var addedRoutes = request.Routes.Where(a => !routes.Select(r => r.Id).Contains(a));

            if (deletedRoutes.Any())
            {
                foreach (var deleted in deletedRoutes)
                {
                    deleted.FunctionId = null;
                    _routeRepository.Update(deleted);
                }
            }

            if (addedRoutes.Any())
            {
                var newRoutes = await _routeRepository.Get().Where(a => addedRoutes.Contains(a.Id)).ToListAsync();
                foreach (var added in newRoutes)
                {
                    added.FunctionId = item.Id;
                    _routeRepository.Update(added);
                }
            }
            //routes

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
