using MES.Domain.Base.Interfaces;
using MES.Domain.DirectCommands.System.SystemRole;
using MES.Domain.Models;
using System.Linq;

namespace MES.Domain.Interfaces.System
{
    public interface ISystemRoleRepository : IRepository<ApplicationRole>
    {
        public IQueryable<UsersInRoleCommand> UsersInRole(string roleName);
    }
}
