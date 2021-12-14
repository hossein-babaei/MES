using MES.Domain.Base.Interfaces;
using MES.Domain.DirectCommands.System.SystemModule;
using MES.Domain.Models;
using System.Threading.Tasks;

namespace MES.Domain.Interfaces.System
{
    public interface ISystemModuleRepository : IRepository<SystemModule>
    {
        public Task<GetModuleWithSubAndFunction> GetGetModuleWithSubAndFunctions();
    }
}
