using AutoMapper;
using MES.Application.ViewModels.Message;
using MES.Application.ViewModels.System;
using MES.Domain.Views;

namespace MES.Application.AutoMapper
{
    public class ViewToViewModelProfile : Profile
    {
        public ViewToViewModelProfile()
        {
            CreateMap<MessageGroupManagementView, MessageGroupManagementViewModel>();
            CreateMap<SystemFunctionWithTranslateView, SystemFunctionWithTranslateViewModel>()
                .ForMember(dto => dto.Url, conf => conf.MapFrom(item => 
                string.IsNullOrEmpty(item.ControllerName) ? "---" :
                string.IsNullOrEmpty(item.QueryString) ? $"/{item.ControllerName}/{item.ActionName}" : $"/{item.ControllerName}/{item.ActionName}{item.QueryString}"));
        }
    }
}
