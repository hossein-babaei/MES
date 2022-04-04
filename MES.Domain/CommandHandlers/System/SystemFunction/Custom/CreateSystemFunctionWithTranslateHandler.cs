using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.System.SystemFunction.Custom;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemFunction.Custom
{
    public class CreateSystemFunctionWithTranslateHandler : IRequestHandler<CreateSystemFunctionWithTranslateCommand, List<PresentationNotifierModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISystemFunctionRepository _repository;
        private readonly ISystemRouteRepository _routeRepository;
        private readonly ISystemLanguageRepository _languageRepository;
        private readonly ISystemTranslateRepository _translateRepository;
        private readonly IPresentationNotifier _notifier;

        public CreateSystemFunctionWithTranslateHandler(IUnitOfWork unitOfWork, ISystemFunctionRepository repository, ISystemRouteRepository routeRepository, ISystemLanguageRepository languageRepository, ISystemTranslateRepository translateRepository, IPresentationNotifier notifier)
        {
            _unitOfWork = unitOfWork;
            _repository = repository;
            _routeRepository = routeRepository;
            _languageRepository = languageRepository;
            _translateRepository = translateRepository;
            _notifier = notifier;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSystemFunctionWithTranslateCommand request, CancellationToken cancellationToken)
        {
            var func = new Models.SystemFunction
            {
                Code = request.Code,
                CreatorId = request.CreatorId,
                Name = request.Name,
                Predecessor = request.Predecessor,
                SubModuleId = request.SubModuleId,
                TableId = request.TableId,
                TableName = request.TableName
            };

            _repository.Add(func);


            //translation section
            var languages = await _languageRepository.Get().AsNoTracking().Where(a => a.IsActive).ToListAsync(cancellationToken: cancellationToken);
            var currentLanguageId = languages.Single(a => a.Name.Equals(request.CurrentCultureName)).Id;

            var availableTranslations = await _translateRepository.Get().AsNoTracking().Where(a => a.Key.Equals(request.Name) && a.Type.Equals(SystemTranslateTypes.NavigationMap)).Select(a => a.LanguageId).ToListAsync(cancellationToken: cancellationToken);
            foreach (var item in languages)
            {
                if (!availableTranslations.Contains(item.Id))
                {
                    if (item.Id.Equals(currentLanguageId))
                    {
                        if (request.TranslateNavigationMap)
                            _translateRepository.Add(new Models.SystemTranslate
                            {
                                Key = request.Name,
                                Value = request.TranslatedName,
                                Type = SystemTranslateTypes.NavigationMap,
                                SystemType = SystemTranslateSystemTypes.NavigationMap,
                                LanguageId = currentLanguageId
                            });

                        _translateRepository.Add(new Models.SystemTranslate
                        {
                            Key = request.Name,
                            Value = request.TranslatedName,
                            Type = SystemTranslateTypes.NavigationMap,
                            SystemType = SystemTranslateSystemTypes.NavigationMap,
                            LanguageId = currentLanguageId
                        });
                    }
                    else
                    {
                        if (request.TranslateNavigationMap)
                            _translateRepository.Add(new Models.SystemTranslate
                            {
                                Key = request.Name,
                                Value = request.Name,
                                Type = SystemTranslateTypes.NavigationMap,
                                SystemType = SystemTranslateSystemTypes.NavigationMap,
                                LanguageId = item.Id
                            });

                        _translateRepository.Add(new Models.SystemTranslate
                        {
                            Key = request.Name,
                            Value = request.Name,
                            Type = SystemTranslateTypes.NavigationMap,
                            SystemType = SystemTranslateSystemTypes.NavigationMap,
                            LanguageId = item.Id
                        });
                    }
                }
            }
            //end of translation section

            try
            {
                await _unitOfWork.CommitAsync();

                var routes = await _routeRepository.Get().Where(a => request.Routes.Contains(a.Id)).ToListAsync(cancellationToken: cancellationToken);
                foreach (var route in routes)
                    route.FunctionId = func.Id;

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
