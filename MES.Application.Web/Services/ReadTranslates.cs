using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.Web.Interfaces;
using MES.Domain.Base.Interfaces;
using Microsoft.AspNetCore.Hosting;
using ReadDirectoryTag;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Web.Services
{
    public class ReadTranslates : IReadTranslates
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _environment;
        private readonly ISystemLanguageService _systemLanguageService;
        private readonly ISystemTranslateService _systemTranslateService;

        public ReadTranslates(IUnitOfWork unitOfWork, IWebHostEnvironment environment, ISystemLanguageService systemLanguageService, ISystemTranslateService systemTranslateService)
        {
            _unitOfWork = unitOfWork;
            _environment = environment;
            _systemLanguageService = systemLanguageService;
            _systemTranslateService = systemTranslateService;
        }

        public async Task ReadAsync()
        {
            ReadAndInsertTag.TagList = new List<Tuple<string, byte, byte>>();
            List<ReadAndInsertTag.InputData> inputList = new();
            inputList.AddRange(new List<ReadAndInsertTag.InputData>
                    {
                new ReadAndInsertTag.InputData()
            {
                DirectoryPath = _environment.ContentRootPath,
                FileSuffix = "cshtml",
                TagName = "@PgLocalizer",
                OpenTag = "\"",
                CloseTag = "\"",
                PhraseType = (byte)SystemTranslateTypes.PageTitle,
                SystemType = (byte)SystemTranslateSystemTypes.PageTitle
            } ,
                new ReadAndInsertTag.InputData()
            {
                DirectoryPath = _environment.ContentRootPath,
                FileSuffix = "cshtml",
                TagName = "PgLocalizer",
                OpenTag = "\"",
                CloseTag = "\"",
                PhraseType = (byte)SystemTranslateTypes.PageTitle,
                SystemType = (byte)SystemTranslateSystemTypes.PageTitle
            } ,
                new ReadAndInsertTag.InputData()
            {
                DirectoryPath = _environment.ContentRootPath,
                FileSuffix = "cshtml",
                TagName = "@Localizer",
                OpenTag = "\"",
                CloseTag = "\"",
                PhraseType = (byte)SystemTranslateTypes.ViewsAndContents,
                SystemType = (byte)SystemTranslateSystemTypes.ViewsAndContents
            } ,
                new ReadAndInsertTag.InputData()
            {
                DirectoryPath = _environment.ContentRootPath,
                FileSuffix = "cshtml",
                TagName = "Localizer",
                OpenTag = "\"",
                CloseTag = "\"",
                PhraseType = (byte)SystemTranslateTypes.ViewsAndContents,
                SystemType = (byte)SystemTranslateSystemTypes.ViewsAndContents
            } ,
                new ReadAndInsertTag.InputData()
            {
                DirectoryPath = _environment.ContentRootPath,
                FileSuffix = "cs",
                TagName = "Display(Name =",
                OpenTag = "\"",
                CloseTag = "\"",
                PhraseType = (byte)SystemTranslateTypes.DataAnnotations,
                SystemType = (byte)SystemTranslateSystemTypes.AnnotationDisplayName
            } ,
                new ReadAndInsertTag.InputData()
            {
                DirectoryPath = _environment.ContentRootPath,
                FileSuffix = "cs",
                TagName = "Required(ErrorMessage =",
                OpenTag = "\"",
                CloseTag = "\"",
                PhraseType = (byte)SystemTranslateTypes.DataAnnotations,
                SystemType = (byte)SystemTranslateSystemTypes.AnnotationErrorMessage
            } ,
                new ReadAndInsertTag.InputData()
                {
                    DirectoryPath = _environment.ContentRootPath,
                    FileSuffix = "cs",
                    TagName = "[StringLength(%ErrorMessage =",
                    OpenTag = "\"",
                    CloseTag = "\"",
                    PhraseType = (byte)SystemTranslateTypes.DataAnnotations,
                    SystemType = (byte)SystemTranslateSystemTypes.AnnotationErrorMessage
                } ,
                new ReadAndInsertTag.InputData()
            {
                DirectoryPath = _environment.ContentRootPath.Remove(_environment.ContentRootPath.Length - 4) + "\\MES.Application",
                FileSuffix = "cs",
                TagName = "Display(Name =",
                OpenTag = "\"",
                CloseTag = "\"",
                PhraseType = (byte)SystemTranslateTypes.DataAnnotations,
                SystemType = (byte)SystemTranslateSystemTypes.AnnotationDisplayName
            } ,
                new ReadAndInsertTag.InputData()
            {
                DirectoryPath = _environment.ContentRootPath.Remove(_environment.ContentRootPath.Length - 4) + "\\MES.Application",
                FileSuffix = "cs",
                TagName = "Required(ErrorMessage =",
                OpenTag = "\"",
                CloseTag = "\"",
                PhraseType = (byte)SystemTranslateTypes.DataAnnotations,
                SystemType = (byte)SystemTranslateSystemTypes.AnnotationErrorMessage
            } ,
                new ReadAndInsertTag.InputData()
                {
                    DirectoryPath = _environment.ContentRootPath.Remove(_environment.ContentRootPath.Length - 4) + "\\MES.Application",
                    FileSuffix = "cs",
                    TagName = "[StringLength(%ErrorMessage =",
                    OpenTag = "\"",
                    CloseTag = "\"",
                    PhraseType = (byte)SystemTranslateTypes.DataAnnotations,
                    SystemType = (byte)SystemTranslateSystemTypes.AnnotationErrorMessage
                } ,
                new ReadAndInsertTag.InputData()
            {
                DirectoryPath = _environment.ContentRootPath,
                FileSuffix = "cs",
                TagName = "_localizer",
                OpenTag = "\"",
                CloseTag = "\"",
                PhraseType = (byte)SystemTranslateTypes.ControllerMessages,
                SystemType = (byte)SystemTranslateSystemTypes.ControllerMessages
            }});

            var languages = await _systemLanguageService.GetActiveLanguages();

            try
            {

                var data = ReadAndInsertTag.ReadWrite(inputList, Library.Configurations.ConfigurationManager.AppSetting["ConnectionStrings:DefaultConnection"], "SystemTranslate", "Key", "LanguageId", "Type", "SystemType", languages.Select(o => o.Id).ToList());

                if (data.Any())
                {
                    var englishLanguages = languages.Where(a => a.LanguageShortName.ToLowerInvariant().Equals("en")).Select(a => a.Id);
                    foreach (var item in data)
                    {
                        string key = item.Key;
                        if (key.Contains("**"))
                            key = key.Split("**")[1];

                        await _systemTranslateService.Create(new ViewModels.System.SystemTranslateViewModel
                        {
                            Key = item.Key,
                            LanguageId = item.LanguageId,
                            Type = (SystemTranslateTypes)item.Type,
                            SystemType = (SystemTranslateSystemTypes)item.SystemType,
                            Value = englishLanguages.Contains(item.LanguageId) ? key : ""
                        });
                    }

                    await _unitOfWork.CommitAsync();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
