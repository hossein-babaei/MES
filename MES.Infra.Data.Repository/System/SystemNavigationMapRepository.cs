using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.DirectCommands.System.SystemNavigationMap;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MES.Infra.Data.Repository.System
{
    public class SystemNavigationMapRepository : Repository<SystemNavigationMap>, ISystemNavigationMapRepository
    {
        public SystemNavigationMapRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        public IQueryable<NavigationMapSearchDataCommand> GetSearchData(string keyword, long languageId, long typeId, List<long> userNavigationMapIdList)
        {
            var db = _dbFactory.DbContext;
            return from a in db.NavigationMap
                   where userNavigationMapIdList.Contains(a.Id)
                   join b in db.SystemTranslate on a.Title equals b.Key into bb
                   from c in bb.DefaultIfEmpty()
                   where a.TypeId.Equals(typeId) && a.IsChild && (a.Type.Equals(NavigationMapTypes.Function) || a.Type.Equals(NavigationMapTypes.Url))
                   && (c == null ? a.Title.Contains(keyword) : c.Type.Equals(SystemTranslateTypes.NavigationMap) && c.Value.Contains(keyword))
                   join d in db.SystemFunction on a.FunctionId equals d.Id into dd
                   from e in dd.DefaultIfEmpty()
                   select new NavigationMapSearchDataCommand
                   {
                       Id = a.Id,
                       RowId = a.RowId,
                       Icon = a.Icon,
                       Parent = db.NavigationMap.AsNoTracking().Where(b => b.TreeId.Equals(a.TreeId.GetAncestor(a.TreeId.GetLevel() - 3 <= 0 ? a.TreeId.GetLevel() - 2 <= 0 ? a.TreeId.GetLevel() - 1 <= 0 ? 1 : a.TreeId.GetLevel() - 1 : a.TreeId.GetLevel() - 2 : a.TreeId.GetLevel() - 3))).Select(b => new NavigationMapSearchParent { Id = b.Id, Icon = b.Icon, Title = b.Title }).FirstOrDefault(),
                       Sequence = a.Sequence,
                       Title = a.Title,
                       Type = a.Type,
                       Url = a.Url
                   };
        }

        public IQueryable<NavigationMapWithTranslateCommand> NavigationMapTreeData(long languageId, long typeId)
        {
            var db = _dbFactory.DbContext;
            return from a in db.NavigationMap
                   join b in db.SystemTranslate on a.Title equals b.Key into bb
                   from c in bb.DefaultIfEmpty()
                   where a.TypeId.Equals(typeId) && (c == null ? true : (c.Type.Equals(SystemTranslateTypes.NavigationMap) && c.LanguageId.Equals(languageId)))
                   select new NavigationMapWithTranslateCommand
                   {
                       Id = a.Id,
                       Icon = a.Icon,
                       ParentId = a.ParentId,
                       Sequence = a.Sequence,
                       Title = a.Title,
                       TranslatedTitle = c != null ? string.IsNullOrEmpty(c.Value) ? "---" : c.Value : "---",
                       Type = a.Type,
                       Url = a.Url,
                       RowId = a.RowId,
                       TreeId = Convert.ToString(a.TreeId),
                       ChildCount = 0,
                       IsExpanded = false,
                       IsVisible = false,
                       HasChild = db.NavigationMap.Any(o => o.ParentId == a.Id),
                       LevelNo = a.TreeId.GetLevel()
                   };
        }

        private List<PresentationNotifierModel> Validation(CommandType commandType, SystemNavigationMap systemNavigationMap)
        {
          return new List<PresentationNotifierModel>();
        }
    }
}
