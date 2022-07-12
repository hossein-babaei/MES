using MES.Application.Library.PresentationNotifier;
using MES.Domain.Core.Commands;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces
{
    public interface IService<DataModel, ViewModel, CreateCommand, EditCommand, DeleteCommand>
                                                            where DataModel : class
                                                            where ViewModel : class
                                                            where CreateCommand : Command
                                                            where EditCommand : Command
                                                            where DeleteCommand : Command
        
    {
        Task<ViewModel> Find(long id);
        Task<ViewModel> Find(string rowId);
        Task<List<ViewModel>> Get();
        Task<IPagedList<ViewModel>> Get(int pageNumber, int pageSize);
        Task<IPagedList<ViewModel>> Get(PagedListRequestModel request, string defaultSortColumn = "Id", string defaultSortType = "desc");
        Task<ViewModel> GetRaw(string rawSql);
        Task<List<ViewModel>> GetRawList(string rawSql);
        Task<List<PresentationNotifierModel>> Create(ViewModel item);
        Task<List<PresentationNotifierModel>> Update(ViewModel item);
        //Task<List<PresentationNotifierModel>> UpdateRange(IEnumerable<ViewModel> list);
        Task<List<PresentationNotifierModel>> Delete(ViewModel item);
        //Task<List<PresentationNotifierModel>> DeleteRange(IEnumerable<ViewModel> list);
        Task<List<PresentationNotifierModel>> Delete(long id);
        Task<List<PresentationNotifierModel>> Delete(string rowId);
    }
}
