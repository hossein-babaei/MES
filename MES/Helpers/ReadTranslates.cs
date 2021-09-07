using MES.Domain;
using MES.Domain.Enums;
using MES.Domain.Models;
using MES.Infra.Data.Context;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using ReadDirectoryTag;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Helpers
{
    public class ReadTranslates
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ReadTranslates(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task ReadAsync()
        {
            ReadAndInsertTag.TagList = new List<Tuple<string, byte, byte>>();
            List<ReadAndInsertTag.InputData> inputList = new List<ReadAndInsertTag.InputData>();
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
                DirectoryPath = _environment.ContentRootPath,
                FileSuffix = "cs",
                TagName = "_localizer",
                OpenTag = "\"",
                CloseTag = "\"",
                PhraseType = (byte)SystemTranslateTypes.ControllerMessages,
                SystemType = (byte)SystemTranslateSystemTypes.ControllerMessages
            }});

            var languages = await _context.SystemLanguage.AsNoTracking().Where(a => a.IsActive).Select(a => new { a.Id, a.LanguageShortName }).ToListAsync();

            try
            {

                var data = ReadAndInsertTag.ReadWrite(inputList, MES.Mvc.Configurations.ConfigurationManager.AppSetting["ConnectionStrings:DefaultConnection"], "SystemTranslate", "Key", "LanguageId", "Type", "SystemType", languages.Select(o => o.Id).ToList());

                if (data.Any())
                {
                    var englishLanguages = languages.Where(a => a.LanguageShortName.ToLowerInvariant().Equals("en")).Select(a => a.Id);
                    foreach (var item in data)
                    {
                        string key = item.Key;
                        if (key.Contains("**"))
                            key = key.Split("**")[1];

                        _context.Add(new SystemTranslate
                        {
                            Key = item.Key,
                            LanguageId = item.LanguageId,
                            Type = (SystemTranslateTypes)item.Type,
                            SystemType = (SystemTranslateSystemTypes)item.SystemType,
                            Value = englishLanguages.Contains(item.LanguageId) ? key : ""
                        });
                    }

                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
