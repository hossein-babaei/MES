using MES.Domain.Base.Interfaces;
using MES.Domain.DirectCommands.System.SystemRoute;
using MES.Domain.Models;
using System.Linq;

namespace MES.Domain.Interfaces.System
{
    public interface ISystemRouteRepository : IRepository<SystemRoute>
    {
        IQueryable<SystemRouteWithFunctionCommand> RouteWithFunction();
    }
}
