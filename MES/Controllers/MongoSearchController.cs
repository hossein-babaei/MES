using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using MES.Application.ViewModels.System;
using MES.Domain.Base.Interfaces;
using MES.Hubs;
using MES.Infra.Data.MongoClient;
using MES.Infra.Data.MongoClient.Models;
using MES.Infra.Data.MongoClient.SearchModels;
using MES.Infra.Data.MongoClient.Services;
using MES.Mvc.Helpers;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using MongoDB.Bson;
using MongoDB.Driver;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Mvc.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class MongoSearchController : BaseController
    {
        private readonly IMapper _autoMapper;
        private readonly IDistributedCache _distributedCache;
        private readonly IMemoryCache _memoryCache;
        private readonly LogMonitorService _logMonitorService;
        private readonly ISystemLanguageService _systemLanguageService;
        private readonly ISystemTranslateService _systemTranslateService;

        public MongoSearchController(IUnitOfWork unitOfWork, IStringLocalizer<MessageResource> localizer, IHubContext<SystemHub> systemHub, IMapper autoMapper, IDistributedCache distributedCache, IMemoryCache memoryCache, LogMonitorService logMonitorService, ISystemLanguageService systemLanguageService, ISystemTranslateService systemTranslateService)
        : base(unitOfWork, systemHub, localizer)
        {
            _autoMapper = autoMapper;
            _distributedCache = distributedCache;
            _memoryCache = memoryCache;
            _logMonitorService = logMonitorService;
            _systemLanguageService = systemLanguageService;
            _systemTranslateService = systemTranslateService;
        }

        [HttpPost("/mongo-search")]
        [ActionType(SystemRouteTypes.Read)]
        [Display(Name = "Get MongoDb Based Search Modal")]
        [ActionFunction("MongoDb Advanced Search")]
        public async Task<JsonResult> Index(string modelName)
        {
           // var models = _memoryCache.Get<List<SystemSearchModelsCacheModel>>(MemoryCacheIds.SystemSearchModel.ToString());
            var models = JsonConvert.DeserializeObject<List<SystemModelWithPropetiesForCacheModel>>(_distributedCache.GetString(DistributedCacheIds.SystemModels.ToString()));
            var model = models.FirstOrDefault(a => a.Name.Equals(modelName));

            List<string> translateKeys = new();
            foreach (var prop in model.Properties)
                translateKeys.Add(model.Name + "**" + prop.Name);

            var defaultColumn = model.Properties.Single(a => a.Name.Equals(model.DefaultSelectedProperty));
            var enumValues = new List<EnumNameValuePairViewModel>();
            if (defaultColumn.Type.ToLower().Contains("|enum") || defaultColumn.Type.ToLower().Contains("|commaseparatedenum"))
            {
                var cachedEnumDataString = await _distributedCache.GetStringAsync(DistributedCacheIds.SystemEnums.ToString());
                var cachedEnumData = JsonConvert.DeserializeObject<List<EnumWithValueCollectionModel>>(cachedEnumDataString);
                var enumData = cachedEnumData.Where(a => a.Name.Equals(defaultColumn.Type.Replace("|enum", "").Replace("|commaSeparatedEnum", ""))).Select(a => a.EnumValues).FirstOrDefault();

                enumValues = _autoMapper.Map<List<SystemEnumValueModel>, List<EnumNameValuePairViewModel>>(enumData);
            }

            var currentLanguageId = await _systemLanguageService.GetLanguageIdByCultureName(CultureInfo.CurrentCulture.Name);
            var translates = await _systemTranslateService.GetTranslatesByKeys(translateKeys, SystemTranslateTypes.DataAnnotations, currentLanguageId.Value, $"{model.Name}**");
            if (translates.Count == 0)
            {
                var translateList = new List<(string Key, string Translate)>();
                foreach (var key in translateKeys)
                    translateList.Add(new(key, key.Split("**")[1]));

                return Json(new { Model = model, Translates = translateList, EnumValues = enumValues });
            }
            else
                return Json(new { Model = model, Translates = translates, EnumValues = enumValues });

        }


        [HttpPost]
        [ActionType(SystemRouteTypes.Execute)]
        [Display(Name = "Log Monitor Search")]
        [ActionFunction("System Log", "ActionInputModel")]
        public async Task<IActionResult> LogMonitor(ActionInputModel param)
        {
            BsonDocument filter = new();
            if (param.Input is not null)
                filter = MakeQueryFilter.GetFiltersWithoutManyRelation(param.Input);

            var sort = MakeQueryFilter.GetSort(param.SortBy, param.SortType, "UtcTimeStamp");

            var pageData = await _logMonitorService.GetAsync(filter, sort, param.PageNumber ?? 1, param.PageSize ?? 30);

            ViewData["Data"] = pageData;
            ViewData["ActionData"] = new ActionOutputModel
            {
                Input = param.Input,
                SortBy = param.SortBy,
                SortType = param.SortType,
                TargetControllerForEditUrl = param.TargetControllerForEditUrl
            };

            return PartialView("_LogMonitorSearch");
        }
    }
}
