using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemRole;
using MES.Domain.Models;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemRoleService : IService<ApplicationRole, SystemRoleViewModel, CreateSystemRoleCommand, EditSystemRoleCommand, DeleteSystemRoleCommand>
    {
        public Task<IPagedList<UsersInRoleViewModel>> UsersInRole(string roleName, int pageNumber, int pageSize);
    }
}
