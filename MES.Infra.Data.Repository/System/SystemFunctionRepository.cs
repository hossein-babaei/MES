using MES.Application.Library.Enums;
using MES.Domain.DirectCommands.System.SystemFunction;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MES.Application.Library.PresentationNotifier;

namespace MES.Infra.Data.Repository.System
{
    public class SystemFunctionRepository : Repository<SystemFunction>, ISystemFunctionRepository
    {
        public SystemFunctionRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        public async Task<List<SupporterFunctionTreeCommand>> GetCreateTreeData(long languageId)
        {
            var db = _dbFactory.DbContext;

            var subModules = await (from a in db.SystemSubModule
                                    join b in db.SystemTranslate on a.Name equals b.Key into c
                                    from d in c.DefaultIfEmpty()
                                    where d == null ? true : d.LanguageId.Value.Equals(languageId) && d.Type.Equals(SystemTranslateTypes.ViewsAndContents)
                                    select new SupporterFunctionTreeCommand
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
                                        TreeId = $"/{a.Id}/",
                                        IsChecked = false
                                    }).AsNoTracking().ToListAsync();

            var functions = await (from a in db.SystemFunction
                                   join b in db.SystemTranslate on a.Name equals b.Key into c
                                   from d in c.DefaultIfEmpty()
                                   where d == null ? true : d.LanguageId.Value.Equals(languageId) && d.Type.Equals(SystemTranslateTypes.NavigationMap)
                                   select new SupporterFunctionTreeCommand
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
                                       TreeId = $"/{a.SubModuleId}/{a.Id}/",
                                       IsChecked = false
                                   }).AsNoTracking().ToListAsync();

            foreach (var item in subModules)
            {
                item.HasChild = functions.Any(a => a.ParentId.Equals(item.Id));
                item.ChildCount = functions.Count(a => a.ParentId.Equals(item.Id));
            }

            List<SupporterFunctionTreeCommand> data = new();
            data.AddRange(subModules);
            data.AddRange(functions);

            return data;
        }

        public async Task<List<SupporterFunctionTreeCommand>> GetEditTreeData(string rowId, long languageId)
        {
            var db = _dbFactory.DbContext;

            var supporterId = await db.SupportTicketingSupporter.AsNoTracking().Where(a => a.RowId.Equals(rowId)).Select(a => a.Id).FirstAsync();
            var supporterAccessList = await db.SupportTicketingSupporterAccess.AsNoTracking().Where(a => a.SupporterId.Equals(supporterId) && !a.ValidTo.HasValue).Select(a => new { a.SubModuleId, a.FunctionId }).ToListAsync();

            var subModules = await (from a in db.SystemSubModule
                                    join b in db.SystemTranslate on a.Name equals b.Key into c
                                    from d in c.DefaultIfEmpty()
                                    where d == null ? true : d.LanguageId.Value.Equals(languageId) && d.Type.Equals(SystemTranslateTypes.ViewsAndContents)
                                    select new SupporterFunctionTreeCommand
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
                                        TreeId = $"/{a.Id}/",
                                        IsChecked = false
                                    }).AsNoTracking().ToListAsync();

            var functions = await (from a in db.SystemFunction
                                   join b in db.SystemTranslate on a.Name equals b.Key into c
                                   from d in c.DefaultIfEmpty()
                                   where d == null ? true : d.LanguageId.Value.Equals(languageId) && d.Type.Equals(SystemTranslateTypes.NavigationMap)
                                   select new SupporterFunctionTreeCommand
                                   {
                                       Code = a.Code,
                                       Id = a.Id,
                                       ParentId = a.SubModuleId,
                                       Title = a.Name,
                                       TranslatedTitle = string.IsNullOrEmpty(d.Value) ? "---" : d.Value,
                                       LevelNo = 1,
                                       HasChild = false,
                                       IsVisible = supporterAccessList.Select(a => a.FunctionId).Contains(a.Id),
                                       IsExpanded = false,
                                       ChildCount = 0,
                                       RowId = a.RowId,
                                       TreeId = $"/{a.SubModuleId}/{a.Id}/",
                                       IsChecked = supporterAccessList.Select(a => a.FunctionId).Contains(a.Id)
                                   }).AsNoTracking().ToListAsync();

            foreach (var item in subModules.AsParallel())
            {
                item.HasChild = functions.Any(a => a.ParentId.Equals(item.Id));
                item.ChildCount = functions.Count(a => a.ParentId.Equals(item.Id));
                item.IsChecked = functions.Where(a => a.ParentId.Equals(item.Id)).Count() == supporterAccessList.Where(a => a.SubModuleId.Equals(item.Id)).Count();
                item.IsChecked = functions.Where(a => a.ParentId.Equals(item.Id)).Any() && item.IsChecked;

                if (item.HasChild && item.IsChecked)
                    item.IsExpanded = true;
                else
                    item.IsExpanded = false;

                if (item.IsChecked)
                    item.IsVisible = true;
                else
                    if (item.LevelNo > 0)
                    item.IsVisible = false;
            }

            List<SupporterFunctionTreeCommand> data = new();
            data.AddRange(subModules);
            data.AddRange(functions);

            return data;
        }

        private List<PresentationNotifierModel> Validation(CommandType commandType, SystemFunction systemFunction)
        {
          return new List<PresentationNotifierModel>();
        }
    }
}
