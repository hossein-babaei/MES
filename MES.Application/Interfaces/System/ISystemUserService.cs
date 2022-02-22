using MES.Application.Library.Models;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemUser;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemUserService : IService<ApplicationUser, SystemUserViewModel, CreateSystemUserCommand, EditSystemUserCommand, DeleteSystemUserCommand>
    {
        public Task<List<UserProfileModel>> GetUserProfileList();
        public Task<string> GetUserNameById(string id);
        public Task<UserProfileModel> GetUserProfileByName(string name);
        public Task<EditUserViewModel> GetEdit(string id);
        public Task<bool> PhoneNumberIsDuplicate(string phoneNumber, string userId);
        public Task<IPagedList<SystemUserListViewModel>> SystemUserList(int? pageNumber, int? pageSize);
        public Task<IPagedList<SystemUserListViewModel>> SystemUserListSearch(PagedListRequestModel request, string defaultSortBy, string defaultSortType);
        public Task<List<SystemUserRolesViewModel>> SystemUserRoles(string userId);
        public Task<IPagedList<SystemUserRolesViewModel>> SystemUserRoles(string userId, int? pageNumber, int? pageSize);
    }
}
