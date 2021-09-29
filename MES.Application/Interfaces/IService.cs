using MES.Domain.Core.Commands;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces
{
    public interface IService<DataModel, ViewModel, CreateCommand, EditCommand>
                                                            where DataModel : class
                                                            where ViewModel : class
                                                            where CreateCommand : Command
                                                            where EditCommand : Command
    {
        Task<ViewModel> Find(long id);
        Task<ViewModel> Find(string rowId);
        Task<List<ViewModel>> Get();
        Task<IPagedList<ViewModel>> Get(int pageNumber, int pageSize);
        Task Create(ViewModel item);
        Task Edit(ViewModel item);
        Task Delete(ViewModel item);
        Task Delete(long id);
        Task Delete(string rowId);
    }
}
