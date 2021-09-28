using MES.Domain.Models;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Domain.Interfaces.System
{
    public interface ISystemTranslateRepository
    {
        IQueryable<SystemTranslate> Get();
        void Add(SystemTranslate systemTranslate);
        void Update(SystemTranslate systemTranslate);
        void Delete(SystemTranslate systemTranslate);
        Task Save();
    }
}
