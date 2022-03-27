using MES.Domain.Views;
using System.Linq;

namespace MES.Domain.Interfaces
{
    public interface IDatabaseViewsRepository
    {
        public IQueryable<MessageGroupManagementView> MessageGroupManagementView();
        public IQueryable<MessageGroupManagementView> MessageGroupManagementViewSql(string query);
        public IQueryable<SystemSecurityRoutesView> SystemSecurityRoutesView();
        public IQueryable<SystemUserListView> SystemUserListView();
    }
}
