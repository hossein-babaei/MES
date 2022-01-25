using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using MES.Application.ViewModels.System;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Mvc.Controllers
{
    public class MongoSearchController : Controller
    {
        private readonly IMapper _autoMapper;
        private readonly IDistributedCache _distributedCache;
        private readonly ISystemLanguageService _systemLanguageService;
        private readonly ISystemTranslateService _systemTranslateService;

        public MongoSearchController(IMapper autoMapper, IDistributedCache distributedCache, ISystemLanguageService systemLanguageService, ISystemTranslateService systemTranslateService)
        {
            _autoMapper = autoMapper;
            _distributedCache = distributedCache;
            _systemLanguageService = systemLanguageService;
            _systemTranslateService = systemTranslateService;
        }

        [HttpPost("/mongo-search")]
        public async Task<JsonResult> Index(string modelName)
        {
            var models = JsonConvert.DeserializeObject<List<SystemModelWithPropetiesForCacheModel>>(_distributedCache.GetString(DistributedCacheIds.SystemModels.ToString()));
            var model = models.FirstOrDefault(a => a.Name.Equals(modelName));

            List<string> translateKeys = new();
            foreach (var prop in model.Properties)
                translateKeys.Add(model.Name + "**" + prop.Name);

            var currentLanguageId = await _systemLanguageService.GetLanguageIdByCultureName(CultureInfo.CurrentCulture.Name);
            var translates = await _systemTranslateService.GetTranslatesByKeys(translateKeys, SystemTranslateTypes.DataAnnotations, currentLanguageId.Value, $"{model.Name}**");
            var translateList = new List<(string Key, string Translate)>();
            if (translates.Count == 0)
                foreach (var key in translateKeys)
                    translateList.Add(new(key, key.Split("**")[1]));

            var defaultColumn = model.Properties.Single(a => a.Name.Equals(model.DefaultSelectedProperty));
            var enumValues = new List<EnumNameValuePairViewModel>();
            if (defaultColumn.Type.ToLower().Contains("|enum") || defaultColumn.Type.ToLower().Contains("|commaseparatedenum"))
            {
                var cachedEnumDataString = await _distributedCache.GetStringAsync(DistributedCacheIds.SystemEnums.ToString());
                var cachedEnumData = JsonConvert.DeserializeObject<List<EnumWithValueCollectionModel>>(cachedEnumDataString);
                var enumData = cachedEnumData.Where(a => a.Name.Equals(defaultColumn.Type.Replace("|enum", "").Replace("|commaSeparatedEnum", ""))).Select(a => a.EnumValues).FirstOrDefault();

                enumValues = _autoMapper.Map<List<SystemEnumValueModel>, List<EnumNameValuePairViewModel>>(enumData);
            }

            return Json(new { Model = model, Translates = translateList, EnumValues = enumValues });
        }
    }
}
