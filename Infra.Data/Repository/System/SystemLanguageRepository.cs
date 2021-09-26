using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Context;
using System.Linq;

namespace MES.Infra.Data.Repository.System
{
    public class SystemLanguageRepository : ISystemLanguageRepository
    {
        private readonly ApplicationDbContext db;

        public SystemLanguageRepository(ApplicationDbContext context)
        {
            db = context;
        }

        public IQueryable<SystemLanguage> GetSystemLanguages()
        {
            return db.SystemLanguage.AsQueryable();
        }
    }
}
