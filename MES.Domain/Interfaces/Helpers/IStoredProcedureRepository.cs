using MES.Domain.Models.StoredProcedure;
using System.Linq;

namespace MES.Domain.Interfaces.Helpers
{
    public interface IStoredProcedureRepository
    {
        public IQueryable<StoredProcedureMaster> GetStoredProcedures();

        public IQueryable<StoredProcedureDetail> GetStoredProcedureDetails(string storedProcedureName);

    }
}
