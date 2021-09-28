using AutoMapper;
using MES.Application.ViewModels;
using MES.Application.ViewModels.System;
using MES.Domain.Models;
using MES.Domain.Models.University;

namespace MES.Application.AutoMapper
{
    public class DomainToViewModelProfile : Profile
    {
        public DomainToViewModelProfile()
        {
            CreateMap<Course, CourseViewModel>();

            CreateMap<SystemLanguage, SystemLanguageViewModel>();

            CreateMap<SystemTranslate, SystemTranslateViewModel>();
            CreateMap<SystemTranslate, TemplateSystemTranslateVM>()
                .ConstructUsing(c => new TemplateSystemTranslateVM
                {
                    Id = c.Id,
                    Key = c.Key,
                    LanguageId = c.LanguageId,
                    LanguageName = c.SystemLanguage.Name,
                    RegionShortName = c.SystemLanguage.RegionShortName,
                    RowId = c.RowId,
                    RowState = Library.Enums.ChangeTrackerState.None,
                    Type = c.Type,
                    Value = c.Value
                });

            CreateMap<SystemHelp, SystemHelpViewModel>();
            CreateMap<SystemHelp, TemplateSystemHelpVM>();
        }
    }
}
