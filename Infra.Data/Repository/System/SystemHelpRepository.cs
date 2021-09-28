using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Context;
using System.Linq;

namespace MES.Infra.Data.Repository.System
{
    public class SystemHelpRepository : ISystemHelpRepository
    {
        private readonly ApplicationDbContext db;

        public SystemHelpRepository(ApplicationDbContext context)
        {
            db = context;
        }

        public IQueryable<SystemHelp> GetSystemHelps()
        {
            return db.SystemHelp.AsQueryable();
        }
    }
}
