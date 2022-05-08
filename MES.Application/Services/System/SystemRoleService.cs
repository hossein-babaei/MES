using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemRole;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Caching.Memory;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Services.System
{
    public class SystemRoleService : Service<ApplicationRole, SystemRoleViewModel, CreateSystemRoleCommand, EditSystemRoleCommand, DeleteSystemRoleCommand>, ISystemRoleService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemRoleRepository _repository;

        public SystemRoleService(ISystemRoleRepository repository, IMediatorHandler bus, IMapper autoMapper, IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache) : base(memoryCache, httpContextAccessor, repository, bus, autoMapper, new CreateSystemRoleCommand(), new EditSystemRoleCommand(), new DeleteSystemRoleCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<IPagedList<UsersInRoleViewModel>> UsersInRole(string roleName, int pageNumber, int pageSize)
        {
            return await _repository.UsersInRole(roleName).ProjectTo<UsersInRoleViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Fullname).ToPagedListAsync(pageNumber, pageSize);
        }
    }
}
