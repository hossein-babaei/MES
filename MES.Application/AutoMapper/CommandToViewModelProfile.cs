using AutoMapper;
using MES.Application.Library.Models;
using MES.Application.ViewModels.Message;
using MES.Application.ViewModels.SupportTicketing;
using MES.Application.ViewModels.System;
using MES.Domain.DirectCommands.Message.MessageRoom;
using MES.Domain.DirectCommands.SupportTicketing.SupportTicketingRoom;
using MES.Domain.DirectCommands.System.SystemFunction;
using MES.Domain.DirectCommands.System.SystemHelp;
using MES.Domain.DirectCommands.System.SystemNavigationMap;
using MES.Domain.DirectCommands.System.SystemRole;
using MES.Domain.DirectCommands.System.SystemRoute;
using MES.Domain.DirectCommands.System.SystemUser;

namespace MES.Application.AutoMapper
{
    public class CommandToViewModelProfile : Profile
    {
        public CommandToViewModelProfile()
        {
            CreateMap<GetMessageDropdownContentCommand, MessageDropdownContentViewModel>();
            CreateMap<GetMessageSidebarCommand, ChatSidebarViewModel>();
            CreateMap<GetHelpByKeyCommand, SystemHelpContentViewModel>();
            CreateMap<SystemRouteWithFunctionCommand, SystemRouteWithFunctionModel>();
            CreateMap<SystemUserListCommand, SystemUserListViewModel>();
            CreateMap<SystemUserRolesCommand, SystemUserRolesViewModel>();
            CreateMap<SystemUserListSearchCommand, SystemUserListViewModel>();
            CreateMap<NavigationMapSearchDataCommand, NavigationMapSearchViewModel>();
            CreateMap<NavigationMapSearchParent, NavigationMapSearchParentViewModel>();
            CreateMap<GetTicketDetailCommand, SupportTicketingDetailViewModel>();
            CreateMap<NavigationMapWithTranslateCommand, NavigationMapWithTranslateViewModel>();
            CreateMap<SupporterFunctionTreeCommand, SupporterFunctionTreeViewModel>();
            CreateMap<UsersInRoleCommand, UsersInRoleViewModel>();
        }
    }
}
