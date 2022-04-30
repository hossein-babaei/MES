using MES.Application.Library.Enums;
using MES.Domain.DirectCommands.System.SystemModule;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MES.Application.Library.PresentationNotifier;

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
                               join d in db.SystemFunctionModel on c.Id equals d.SystemFunctionId into dd
                               from dx in dd.DefaultIfEmpty()
                               join e in db.SystemModelProperties on dx.SystemModelId equals e.SystemModelId into ee
                               from ex in ee.DefaultIfEmpty()
                               select new
                               {
                                   moduleId = a.Id,
                                   subModules = new { b.Id, b.ModuleId },
                                   functions = new { c.Id, c.SubModuleId },
                                   models = dx == null ? new { SystemModelId = 0L, SystemFunctionId = 0L } : new { dx.SystemModelId, dx.SystemFunctionId },
                                   modelProperties = ex == null ? new { Id = 0L, SystemModelId = 0L } : new { ex.Id, ex.SystemModelId }
                               }).ToListAsync();


            var data = new GetModuleWithSubAndFunction
            {
                ModuleIds = query.Select(a => a.moduleId).Distinct().ToList(),
                SubModules = query.Select(a => (a.subModules.Id, a.subModules.ModuleId)).Distinct().ToList(),
                Functions = query.Select(a => (a.functions.Id, a.functions.SubModuleId)).Distinct().ToList(),
                Models = query.Where(a => a.models.SystemFunctionId > 0 && a.models.SystemModelId > 0).Select(a => (a.models.SystemModelId, a.models.SystemFunctionId)).Distinct().ToList(),
                ModelProperties = query.Where(a => a.modelProperties.Id > 0 && a.modelProperties.SystemModelId > 0).Select(a => (a.modelProperties.Id, a.modelProperties.SystemModelId)).Distinct().ToList()
            };


            return data;
        }

        private List<PresentationNotifierModel> Validation(CommandType commandType, SystemModule systemModule)
        {
           return new List<PresentationNotifierModel>();
        }
    }
}
