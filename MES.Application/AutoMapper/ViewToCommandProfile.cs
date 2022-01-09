using AutoMapper;
using MES.Domain.DirectCommands.System.SystemRoute;
using MES.Domain.DirectCommands.System.SystemUser;
using MES.Domain.Views;

namespace MES.Application.AutoMapper
{
    public class ViewToCommandProfile : Profile
    {
        public ViewToCommandProfile()
        {
            CreateMap<SystemUserListView, SystemUserListSearchCommand>();
            CreateMap<SystemSecurityRoutesView, SystemRouteWithFunctionCommand>();
        }
    }
}
