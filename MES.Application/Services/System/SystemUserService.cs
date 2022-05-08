using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.StaticContents;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemUser;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using MES.Application.Library.Extenstions;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;
using MES.Domain.Interfaces.Helpers;
using System.Collections.Generic;
using MES.Application.Library.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;

namespace MES.Application.Services.System
{
    public class SystemUserService : Service<ApplicationUser, SystemUserViewModel, CreateSystemUserCommand, EditSystemUserCommand, DeleteSystemUserCommand>, ISystemUserService
    {
        private readonly IMapper _autoMapper;
        private readonly IAdvancedSearch _advancedSearch;
        private readonly ISystemUserRepository _repository;

        public SystemUserService(IAdvancedSearch advancedSearch, ISystemUserRepository repository, IMediatorHandler bus, IMapper autoMapper, IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache) : base(memoryCache, httpContextAccessor, repository, bus, autoMapper, new CreateSystemUserCommand(), new EditSystemUserCommand(), new DeleteSystemUserCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
            _advancedSearch = advancedSearch;
        }

        public async Task<EditUserViewModel> GetEdit(string id)
        {
            return await _repository.Get().Where(a => a.Id.Equals(id)).AsNoTracking().ProjectTo<EditUserViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync();
        }

        public async Task<string> GetUserNameById(string id)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.Id.Equals(id)).Select(a => a.UserName).FirstOrDefaultAsync();
        }

        public async Task<UserProfileModel> GetUserProfileByName(string name)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.UserName.Equals(name)).ProjectTo<UserProfileModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync();
        }

        public async Task<List<UserProfileModel>> GetUserProfileList()
        {
            return await _repository.Get().AsNoTracking().ProjectTo<UserProfileModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<bool> PhoneNumberIsDuplicate(string phoneNumber, string userId)
        {
            return await _repository.Get().AnyAsync(a => a.PhoneNumber.Equals(phoneNumber) && !a.Id.Equals(userId));
        }

        public async Task<IPagedList<SystemUserListViewModel>> SystemUserList(int? pageNumber, int? pageSize)
        {
            return await _repository.SystemUserList().AsNoTracking().ProjectTo<SystemUserListViewModel>(_autoMapper.ConfigurationProvider)
                .OrderByDescending(a => a.RegisterDate).ToPagedListAsync(pageNumber ?? 1, pageSize ?? PagedListDefaults.GetPageSize());
        }

        public async Task<IPagedList<SystemUserListViewModel>> SystemUserListSearch(PagedListRequestModel request, string defaultSortBy, string defaultSortType)
        {
            request = _advancedSearch.ProccessRequest(request, defaultSortBy, defaultSortType);

            return await _repository.SystemUserSearchList(_advancedSearch.MakeQuery(request.Input, "SystemUserListView")).ProjectTo<SystemUserListViewModel>(_autoMapper.ConfigurationProvider)
                .OrderBy(request.SortBy, request.SortType).ToPagedListAsync(request);
        }

        public async Task<IPagedList<SystemUserRolesViewModel>> SystemUserRoles(string userId, int? pageNumber, int? pageSize)
        {
            return await _repository.SystemUserRoles(userId).AsNoTracking().OrderBy(a => a.Name).ProjectTo<SystemUserRolesViewModel>(_autoMapper.ConfigurationProvider)
                .OrderBy(a => a.Name).ToPagedListAsync(pageNumber ?? 1, pageSize ?? PagedListDefaults.GetPageSize());
        }

        public async Task<List<SystemUserRolesViewModel>> SystemUserRoles(string userId)
        {
            return await _repository.SystemUserRoles(userId).AsNoTracking().ProjectTo<SystemUserRolesViewModel>(_autoMapper.ConfigurationProvider)
                .OrderBy(a => a.Name).ToListAsync();
        }
    }
}
