using MES.Application.Library.Enums;
using MES.Domain.DirectCommands.System.SystemUser;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;
using System.Linq;

namespace MES.Infra.Data.Repository.System
{
    public class SystemUserRepository : Repository<ApplicationUser>, ISystemUserRepository
    {
        public SystemUserRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        public IQueryable<SystemUserListCommand> SystemUserList()
        {
            var db = _dbFactory.DbContext;

            return from a in db.ApplicationUser
                   join b in db.UserRoles on a.Id equals b.UserId into bb
                   from c in bb.DefaultIfEmpty()
                   select new SystemUserListCommand
                   {
                       Avatar = a.Avatar,
                       Email = a.Email,
                       Firstname = a.Firstname,
                       HasRole = c != null,
                       Id = a.Id,
                       Lastname = a.Lastname,
                       PhoneNumber = a.PhoneNumber,
                       RegisterDate = a.RegisterDate,
                       UserName = a.UserName
                   };
        }

        private bool Validation(CommandType commandType, ApplicationUser applicationUser)
        {
            return true;
        }
    }
}
