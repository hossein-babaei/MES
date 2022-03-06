using MES.Application.Library.Enums;
using MES.Domain.Base.Interfaces;
using MES.Domain.DirectCommands.System.SystemHelp;
using MES.Domain.Models;
using System.Linq;

namespace MES.Domain.Interfaces.System
{
    public interface ISystemHelpRepository : IRepository<SystemHelp>
    {
        IQueryable<GetHelpByKeyCommand> GetHelpByKey(string key, long languageId, SystemTranslateTypes type);         
    }
}
