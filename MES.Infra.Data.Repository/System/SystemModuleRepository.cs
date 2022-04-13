using MES.Application.Library.Enums;
using MES.Domain.DirectCommands.System.SystemModule;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace MES.Infra.Data.Repository.System
{
    public class SystemModuleRepository : Repository<SystemModule>, ISystemModuleRepository
    {
        public SystemModuleRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        public async Task<GetModuleWithSubAndFunction> GetGetModuleWithSubAndFunctions()
        {
            var db = _dbFactory.DbContext;

            var query = await (from a in db.SystemModule
                               join b in db.SystemSubModule on a.Id equals b.ModuleId
                               join c in db.SystemFunction on b.Id equals c.SubModuleId
                               join d in db.SystemFunctionModel on c.Id equals d.SystemFunctionId
                               join e in db.SystemModelProperties on d.SystemModelId equals e.SystemModelId
                               select new { moduleId = a.Id, subModules = new { b.Id, b.ModuleId }, functions = new { c.Id, c.SubModuleId }, models = new { d.SystemModelId, d.SystemFunctionId}, modelProperties = new { e.Id, e.SystemModelId } }).ToListAsync();


            var data = new GetModuleWithSubAndFunction
            {
                ModuleIds = query.Select(a => a.moduleId).Distinct().ToList(),
                SubModules = query.Select(a => (a.subModules.Id, a.subModules.ModuleId)).Distinct().ToList(),
                Functions = query.Select(a => (a.functions.Id, a.functions.SubModuleId)).Distinct().ToList(),
                Models = query.Select(a => (a.models.SystemModelId, a.models.SystemFunctionId)).Distinct().ToList(),
                ModelProperties = query.Select(a => (a.modelProperties.Id, a.modelProperties.SystemModelId)).Distinct().ToList()
            };


            return data;
        }

        private bool Validation(CommandType commandType, SystemModule systemModule)
        {
            return true;
        }
    }
}
