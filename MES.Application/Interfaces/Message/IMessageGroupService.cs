using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.Message;
using MES.Domain.Commands.Message.MessageGroup;
using MES.Domain.Models.Message;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.Message
{
    public interface IMessageGroupService : IService<MessageGroup, MessageGroupViewModel, CreateMessageGroupCommand, EditMessageGroupCommand, DeleteMessageGroupCommand>
    {
        public Task<bool> Any(string rowId);
        public Task<List<PresentationNotifierModel>> EditMessageGroupCustom(EditMessageGroupCustomViewModel input);
        public Task<List<MessageGroupViewModel>> FindByTitle(string key);
        public Task<GetEditMessageGroupViewModel> GetEditMessageGroup(string id);
        public Task<IPagedList<MessageGroupViewModel>> GetManagementData(int pageNumber, int pageSize, string ownerId);
        public Task<IPagedList<MessageGroupViewModel>> GetManagementData(PagedListRequestModel requestModel, string query, string ownerId);

        public Task<IPagedList<MessageGroupManagementViewModel>> GetPublicGroupManagementData(int pageNumber, int pageSize);
        public Task<IPagedList<MessageGroupManagementViewModel>> GetPublicGroupManagementData(PagedListRequestModel requestModel, string query);
    }
}
