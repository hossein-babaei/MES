using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.DirectCommands.System.SystemUser;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace MES.Infra.Data.Repository.System
{
    public class SystemUserRepository : Repository<ApplicationUser>, ISystemUserRepository
    {
        private readonly IMapper _autoMapper;

        public SystemUserRepository(DbFactory dbFactory, IMapper autoMapper) : base(dbFactory) {
            _validation = Validation;
            _autoMapper = autoMapper;
        }

        public IQueryable<SystemUserListCommand> SystemUserList()
        {
            var db = _dbFactory.DbContext;

            return from a in db.ApplicationUser
                   select new SystemUserListCommand
                   {
                       Avatar = a.Avatar,
                       Email = a.Email,
                       Firstname = a.Firstname,
                       HasRole = db.UserRoles.Any(b => b.UserId.Equals(a.Id)),
                       Id = a.Id,
                       Lastname = a.Lastname,
                       PhoneNumber = a.PhoneNumber,
                       RegisterDate = a.RegisterDate,
                       UserName = a.UserName
                   };
        }

        public IQueryable<SystemUserRolesCommand> SystemUserRoles(string userId)
        {
            var db = _dbFactory.DbContext;

            return from a in db.UserRoles
                   join b in db.Roles on a.RoleId equals b.Id
                   where a.UserId.Equals(userId)
                   select new SystemUserRolesCommand
                   {
                       Id = b.Id,
                       Name = b.Name
                   };
        }

        public IQueryable<SystemUserListSearchCommand> SystemUserSearchList(string sqlQuery)
        {
            var db = _dbFactory.DbContext;
            return db.SystemUserListView.FromSqlRaw(sqlQuery).ProjectTo<SystemUserListSearchCommand>(_autoMapper.ConfigurationProvider);
        }

        private List<PresentationNotifierModel> Validation(CommandType commandType, ApplicationUser applicationUser)
        {
           return new List<PresentationNotifierModel>();
        }
    }
}
