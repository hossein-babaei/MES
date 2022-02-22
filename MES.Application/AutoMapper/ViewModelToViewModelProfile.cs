using AutoMapper;
using MES.Application.ViewModels.System;

namespace MES.Application.AutoMapper
{
    public class ViewModelToViewModelProfile : Profile
    {
        public ViewModelToViewModelProfile()
        {
            CreateMap<SystemEnumValueViewModel, EnumNameValuePairViewModel>()
                .ForMember(dto => dto.Name, conf => conf.MapFrom(item => item.EnumValName))
                .ForMember(dto => dto.Value, conf => conf.MapFrom(item => item.EnumValValue));

            CreateMap<SystemNavigationMapTypeViewModel, ChangeNavigationMapDropDownViewModel>();
        }
    }
}
