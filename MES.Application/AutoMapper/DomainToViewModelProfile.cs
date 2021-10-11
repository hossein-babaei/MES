using AutoMapper;
using MES.Application.ViewModels.System;
using MES.Domain.Models;

namespace MES.Application.AutoMapper
{
    public class DomainToViewModelProfile : Profile
    {
        public DomainToViewModelProfile()
        {
            CreateMap<SystemColumn, SystemColumnViewModel>();

            CreateMap<SystemEnum, SystemEnumViewModel>();

            CreateMap<SystemEnumValue, SystemEnumValueViewModel>();

            CreateMap<SystemFunction, SystemFunctionViewModel>();

            CreateMap<SystemHelp, SystemHelpViewModel>();
            CreateMap<SystemHelp, TemplateSystemHelpVM>();

            CreateMap<SystemLanguage, SystemLanguageViewModel>();

            CreateMap<SystemLoginSlider, SystemLoginSliderViewModel>();

            CreateMap<SystemModel, SystemModelViewModel>();

            CreateMap<SystemModelProperty, SystemModelPropertyViewModel>();

            CreateMap<SystemModelSearchDefault, SystemModelSearchDefaultViewModel>();

            CreateMap<SystemModule, SystemModuleViewModel>();

            CreateMap<SystemNavigationMap, SystemNavigationMapViewModel>();

            CreateMap<SystemNavigationMapIconGallery, SystemNavigationMapIconGalleryViewModel>();

            CreateMap<SystemNavigationMapType, SystemNavigationMapTypeViewModel>();

            CreateMap<SystemSecurityRolePermission, SystemSecurityRolePermissionViewModel>();

            CreateMap<SystemSecurityRolePermissionType, SystemSecurityRolePermissionTypeViewModel>();

            CreateMap<SystemSecurityRoute, SystemSecurityRouteViewModel>();

            CreateMap<SystemSecurityUserPermission, SystemSecurityUserPermissionViewModel>();

            CreateMap<SystemSecurityUserPermissionType, SystemSecurityUserPermissionTypeViewModel>();

            CreateMap<SystemSubModule, SystemSubModuleViewModel>();

            CreateMap<SystemTranslate, SystemTranslateViewModel>();
            CreateMap<SystemTranslate, TemplateSystemTranslateVM>()
                .ForMember(dto => dto.LanguageName, conf => conf.MapFrom(item => item.SystemLanguage.Name))
                .ForMember(dto => dto.RegionShortName, conf => conf.MapFrom(item => item.SystemLanguage.RegionShortName))
                .ForMember(dto => dto.RowState, conf => conf.MapFrom (item => Library.Enums.ChangeTrackerState.None));
        }
    }
}
