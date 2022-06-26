using MES.Domain.Models;
using MES.Domain.Views;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace MES.Domain.Interfaces
{
    public interface IDatabaseViewsRepository
    {
        public IQueryable<MessageGroupManagementView> MessageGroupManagementView();
        public IQueryable<MessageGroupManagementView> MessageGroupManagementViewSql(Expression<Func<MessageGroupManagementView, bool>> expression);

        public IQueryable<SchedulerActionPlanView> SchedulerActionPlanView();
        public IQueryable<SchedulerActionPlanView> SchedulerActionPlanView(Expression<Func<SchedulerActionPlanView, bool>> expression);

        public IQueryable<SupporterListView> SupporterListView();
        public IQueryable<SupporterListView> SupporterListView(Expression<Func<SupporterListView, bool>> expression);

        public IQueryable<SupportTicketingListView> SupportTicketingListView();
        public IQueryable<SupportTicketingListView> SupportTicketingListView(Expression<Func<SupportTicketingListView, bool>> expression);

        public IQueryable<SystemFunctionWithTranslateView> SystemFunctionWithTranslateView();
        public IQueryable<SystemFunctionWithTranslateView> SystemFunctionWithTranslateView(Expression<Func<SystemFunctionWithTranslateView, bool>> expression);

        public IQueryable<SystemHelpManagementView> SystemHelpManagementView();
        public IQueryable<SystemHelpManagementView> SystemHelpManagementView(Expression<Func<SystemHelpManagementView, bool>> expression);

        public IQueryable<SystemSecurityRoutesView> SystemSecurityRoutesView();
        public IQueryable<SystemUserListView> SystemUserListView();

        public IQueryable<UserSupportTicketingListView> UserSupportTicketingListView();
        public IQueryable<UserSupportTicketingListView> UserSupportTicketingListView(Expression<Func<UserSupportTicketingListView, bool>> expression);
    }
}
