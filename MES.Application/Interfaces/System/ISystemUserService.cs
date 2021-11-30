using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemUser;
using MES.Domain.Models;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemUserService : IService<ApplicationUser, SystemUserViewModel, CreateSystemUserCommand, EditSystemUserCommand, DeleteSystemUserCommand>
    {
        public Task<EditUserViewModel> GetEdit(string id);
        public Task<bool> PhoneNumberIsDuplicate(string phoneNumber, string userId);
        public Task<IPagedList<SystemUserListViewModel>> SystemUserList(int? pageNumber, int? pageSize);
        public Task<IPagedList<SystemUserListViewModel>> SystemUserListSearch(PagedListRequestModel request, string defaultSortBy, string defaultSortType);
    }
}
