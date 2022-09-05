using MES.Domain.Interfaces.Helpers;
using MES.Domain.Models.StoredProcedure;
using MES.Infra.Data.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace MES.Infra.Data.Repository.Helpers
{
    public class StoredProcedureRepository : IStoredProcedureRepository
    {
        private readonly ApplicationDbContext _context;

        public StoredProcedureRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<StoredProcedureDetail> GetStoredProcedureDetails(string storedProcedureName)
        {
            string query = $"Select replace(p.name,'@','') as ParameterName, t.name as ParameterType from sys.parameters p join sys.types t on p.system_type_id = t.system_type_id and p.user_type_id = t.user_type_id Where p.object_id in (Select procedures.object_id From sys.procedures where name not like 'sp_%' and procedures.name = '{storedProcedureName}')";
            return _context.StoredProcedureDetail.FromSqlRaw(query);
        }

        public IQueryable<StoredProcedureMaster> GetStoredProcedures()
        {
            return _context.StoredProcedureMaster.FromSqlRaw("Select name as Name From sys.procedures where name not like 'sp_%'");
        }
    }
}
