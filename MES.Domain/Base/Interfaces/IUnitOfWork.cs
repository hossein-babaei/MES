using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace MES.Domain.Base.Interfaces
{
    public interface IUnitOfWork
    {
        Task<int> CommitAsync();
    }
}
