using AutoMapper;
using MES.Application.ViewModels.Message;
using MES.Domain.Views;

namespace MES.Application.AutoMapper
{
    public class ViewToViewModelProfile : Profile
    {
        public ViewToViewModelProfile()
        {
            CreateMap<MessageGroupManagementView, MessageGroupManagementViewModel>();
        }
    }
}
