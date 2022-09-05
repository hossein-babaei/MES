using MES.Application.ViewModels.StoredProcedure;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.Helpers
{
    public interface IStoredProcedureService
    {
        public Task<List<StoredProcedureMasterViewModel>> StoredProcedures();

        public Task<IPagedList<StoredProcedureMasterViewModel>> StoredProcedures(int pageNumber, int pageSize);

        public Task<IPagedList<StoredProcedureMasterViewModel>> StoredProcedures(PagedListRequestModel requestModel);

        public Task<List<StoredProcedureDetailViewModel>> StoredProcedureDetails(string name);
    }
}
