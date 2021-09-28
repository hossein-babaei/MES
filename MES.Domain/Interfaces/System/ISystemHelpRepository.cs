using MES.Domain.Models;
using System.Linq;

namespace MES.Domain.Interfaces.System
{
    public interface ISystemHelpRepository
    {
        IQueryable<SystemHelp> GetSystemHelps();
    }
}
