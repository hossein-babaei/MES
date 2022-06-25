using MES.Domain.Base.Interfaces;
using MES.Domain.DirectCommands.System.SystemUser;
using MES.Domain.Models;
using System.Linq;
using System.Linq.Expressions;

namespace MES.Domain.Interfaces.System
{
    public interface ISystemUserRepository : IRepository<ApplicationUser>
    {
        public IQueryable<SystemUserListCommand> SystemUserList();
        public IQueryable<SystemUserListSearchCommand> SystemUserSearchList(string sqlQuery);
        public IQueryable<SystemUserRolesCommand> SystemUserRoles(string userId);
    }
}
