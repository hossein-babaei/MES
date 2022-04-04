using MES.Application.Library.Enums;
using MES.Domain.DirectCommands.System.SystemFunction;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace MES.Infra.Data.Repository.System
{
    public class SystemFunctionRepository : Repository<SystemFunction>, ISystemFunctionRepository
    {
        public SystemFunctionRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        public async Task<List<CreateSupporterFunctionTreeCommand>> GetCreateTreeData(long languageId)
        {
            var db = _dbFactory.DbContext;

            var subModules = await (from a in db.SystemSubModule
                                    join b in db.SystemTranslate on a.Name equals b.Key into c
                                    from d in c.DefaultIfEmpty()
                                    where d == null ? true : d.LanguageId.Value.Equals(languageId) && d.Type.Equals(SystemTranslateTypes.ViewsAndContents)
                                    select new CreateSupporterFunctionTreeCommand
                                    {
                                        Code = a.Code,
                                        Id = a.Id,
                                        ParentId = 0,
                                        Title = a.Name,
                                        TranslatedTitle = string.IsNullOrEmpty(d.Value) ? "---" : d.Value,
                                        IsExpanded = false,
                                        IsVisible = true,
                                        RowId = a.RowId,
                                        LevelNo = 0,
                                        HasChild = false,
                                        ChildCount = 0,
                                        TreeId = $"/{a.Id}/"
                                    }).AsNoTracking().ToListAsync();

            var functions = await (from a in db.SystemFunction
                                   join b in db.SystemTranslate on a.Name equals b.Key into c
                                   from d in c.DefaultIfEmpty()
                                   where d == null ? true : d.LanguageId.Value.Equals(languageId) && d.Type.Equals(SystemTranslateTypes.NavigationMap)
                                   select new CreateSupporterFunctionTreeCommand
                                   {
                                       Code = a.Code,
                                       Id = a.Id,
                                       ParentId = a.SubModuleId,
                                       Title = a.Name,
                                       TranslatedTitle = string.IsNullOrEmpty(d.Value) ? "---" : d.Value,
                                       LevelNo = 1,
                                       HasChild = false,
                                       IsVisible = false,
                                       IsExpanded = false,
                                       ChildCount = 0,
                                       RowId = a.RowId,
                                       TreeId = $"/{a.SubModuleId}/{a.Id}/"
                                   }).AsNoTracking().ToListAsync();

            foreach (var item in subModules)
            {
                item.HasChild = functions.Any(a => a.ParentId.Equals(item.Id));
                item.ChildCount = functions.Count(a => a.ParentId.Equals(item.Id));
            }

            List<CreateSupporterFunctionTreeCommand> data = new();
            data.AddRange(subModules);
            data.AddRange(functions);

            return data;
        }

        private bool Validation(CommandType commandType, SystemFunction systemFunction)
        {
           return true;
        }
    }
}
