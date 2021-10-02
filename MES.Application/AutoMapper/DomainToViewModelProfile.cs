using AutoMapper;
using MES.Application.ViewModels.System;
using MES.Domain.Models;

namespace MES.Application.AutoMapper
{
    public class DomainToViewModelProfile : Profile
    {
        public DomainToViewModelProfile()
        {
            CreateMap<SystemLanguage, SystemLanguageViewModel>();

            CreateMap<SystemTranslate, SystemTranslateViewModel>();
            CreateMap<SystemTranslate, TemplateSystemTranslateVM>()
                .ForMember(dto => dto.LanguageName, conf => conf.MapFrom(item => item.SystemLanguage.Name))
                .ForMember(dto => dto.RegionShortName, conf => conf.MapFrom(item => item.SystemLanguage.RegionShortName))
                .ForMember(dto => dto.RowState, conf => conf.MapFrom (item => Library.Enums.ChangeTrackerState.None));


            CreateMap<SystemHelp, SystemHelpViewModel>();
            CreateMap<SystemHelp, TemplateSystemHelpVM>();
        }
    }
}
