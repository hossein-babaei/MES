using AutoMapper;
using MES.Application.ViewModels.Message;
using MES.Application.ViewModels.Scheduler;
using MES.Application.ViewModels.SupportTicketing;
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
            CreateMap<SchedulerActionPlanView, SchedulerActionPlanManagementViewModel>()
                .ForMember(dto => dto.IsActive, conf => conf.MapFrom(item => item.ActionIsActive || item.PlanIsActive));
            CreateMap<SystemHelpManagementView, SystemHelpManagementViewModel>()
                .ForMember(dto => dto.AdminName, conf => conf.MapFrom(item => item.Firstname + " " + item.Lastname));
            CreateMap<SupportTicketingListView, SupportTicketingListViewModel>()
                .ForMember(dto => dto.StarterName, conf => conf.MapFrom(item => item.Firstname + " " + item.Lastname));
            CreateMap<UserSupportTicketingListView, UserSupportTicketingListViewModel>();
            CreateMap<SupporterListView, SupporterListViewModel>()
                .ForMember(dto => dto.FullName, conf => conf.MapFrom(item => item.Firstname + " " + item.Lastname));
        }
    }
}
