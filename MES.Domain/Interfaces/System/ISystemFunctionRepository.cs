using MES.Domain.Base.Interfaces;
using MES.Domain.DirectCommands.System.SystemFunction;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Domain.Interfaces.System
{
    public interface ISystemFunctionRepository : IRepository<SystemFunction>
    {
        public Task<List<CreateSupporterFunctionTreeCommand>> GetCreateTreeData(long languageId);
    }
}
