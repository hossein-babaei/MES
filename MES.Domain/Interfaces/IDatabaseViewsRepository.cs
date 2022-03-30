using MES.Domain.Views;
using System.Linq;

namespace MES.Domain.Interfaces
{
    public interface IDatabaseViewsRepository
    {
        public IQueryable<MessageGroupManagementView> MessageGroupManagementView();
        public IQueryable<MessageGroupManagementView> MessageGroupManagementViewSql(string query);

        public IQueryable<SchedulerActionPlanView> SchedulerActionPlanView();
        public IQueryable<SchedulerActionPlanView> SchedulerActionPlanView(string query);

        public IQueryable<SupporterListView> SupporterListView();
        public IQueryable<SupporterListView> SupporterListView(string query);

        public IQueryable<SupportTicketingListView> SupportTicketingListView();
        public IQueryable<SupportTicketingListView> SupportTicketingListView(string query);

        public IQueryable<SystemFunctionWithTranslateView> SystemFunctionWithTranslateView();
        public IQueryable<SystemFunctionWithTranslateView> SystemFunctionWithTranslateView(string query);

        public IQueryable<SystemHelpManagementView> SystemHelpManagementView();
        public IQueryable<SystemHelpManagementView> SystemHelpManagementView(string query);

        public IQueryable<SystemSecurityRoutesView> SystemSecurityRoutesView();
        public IQueryable<SystemUserListView> SystemUserListView();

        public IQueryable<UserSupportTicketingListView> UserSupportTicketingListView();
        public IQueryable<UserSupportTicketingListView> UserSupportTicketingListView(string query);
    }
}
