using AutoMapper;
using MES.Application.ViewModels.System;
using MES.Domain.DirectCommands.System.SystemUser;

namespace MES.Application.AutoMapper
{
    public class CommandToViewModelProfile : Profile
    {
        public CommandToViewModelProfile()
        {
            CreateMap<SystemUserListCommand, SystemUserListViewModel>();
            CreateMap<SystemUserRolesCommand, SystemUserRolesViewModel>();
            CreateMap<SystemUserListSearchCommand, SystemUserListViewModel>();
        }
    }
}
