using System.Threading.Tasks;

namespace MES.Application.Web.Interfaces
{
    public interface IMemoryCacheEntryUpdater
    {
        Task UpdateUserProfileListCache();
        Task UpdateNavigationMapTypeCache();
        Task UpdateUserSecurityTree(string userId, string userName);
        Task UpdateUserProfileCache(string userId, string userName);
        void RemoveUserNavigationMapCacheList();
        void RemoveUserNavigationMapCacheList(long navigationMapTypeId);
        Task UpdateSecurityRouteWithFunctionCache(string languageName);

    }
}
