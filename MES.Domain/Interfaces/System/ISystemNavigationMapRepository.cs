using MES.Domain.Base.Interfaces;
using MES.Domain.DirectCommands.System.SystemNavigationMap;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Linq;

namespace MES.Domain.Interfaces.System
{
    public interface ISystemNavigationMapRepository : IRepository<SystemNavigationMap>
    {
        public IQueryable<NavigationMapWithTranslateCommand> NavigationMapTreeData(long languageId, long typeId);
        public IQueryable<NavigationMapSearchDataCommand> GetSearchData(string keyword, long languageId, long typeId, List<long> userNavigationMapIdList);
    }
}
