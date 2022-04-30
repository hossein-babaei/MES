using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.DirectCommands.System.SystemRole;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;
using System.Collections.Generic;
using System.Linq;

namespace MES.Infra.Data.Repository.System
{
    public class SystemRoleRepository : Repository<ApplicationRole>, ISystemRoleRepository
    {
        public SystemRoleRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        public IQueryable<UsersInRoleCommand> UsersInRole(string roleName)
        {
            var db = _dbFactory.DbContext;

            return from a in db.UserRoles
                   join b in db.ApplicationRole on a.RoleId equals b.Id
                   join c in db.ApplicationUser on a.UserId equals c.Id
                   where b.Name.Equals(roleName)
                   select new UsersInRoleCommand { Id = c.Id, Fullname = c.Firstname + " " + c.Lastname };
        }

        private List<PresentationNotifierModel> Validation(CommandType commandType, ApplicationRole applicationRole)
        {
           return new List<PresentationNotifierModel>();
        }
    }
}
