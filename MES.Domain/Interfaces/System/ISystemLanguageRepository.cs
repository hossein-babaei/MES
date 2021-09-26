using MES.Domain.Models;
using System.Linq;

namespace MES.Domain.Interfaces.System
{
    public interface ISystemLanguageRepository
    {
        IQueryable<SystemLanguage> GetSystemLanguages();
    }
}
