using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Context;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Infra.Data.Repository.System
{
    public class SystemTranslateRepository : ISystemTranslateRepository
    {
        private readonly ApplicationDbContext db;

        public SystemTranslateRepository(ApplicationDbContext context)
        {
            db = context;
        }

        public void Add(SystemTranslate systemTranslate)
        {
            db.Add(systemTranslate);
        }

        public void Delete(SystemTranslate systemTranslate)
        {
            db.Remove(systemTranslate);
        }

        public IQueryable<SystemTranslate> Get()
        {
            return db.SystemTranslate.AsQueryable();
        }

        public async Task Save()
        {
            await db.SaveChangesAsync();
        }

        public void Update(SystemTranslate systemTranslate)
        {
            db.Update(systemTranslate);
        }
    }
}
