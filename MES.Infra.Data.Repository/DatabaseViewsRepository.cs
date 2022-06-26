using MES.Domain.Interfaces;
using MES.Domain.Views;
using MES.Infra.Data.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Linq.Expressions;

namespace MES.Infra.Data.Repository
{
    public class DatabaseViewsRepository : IDatabaseViewsRepository
    {
        private readonly ApplicationDbContext _context;

        public DatabaseViewsRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<MessageGroupManagementView> MessageGroupManagementView()
        {
            return _context.MessageGroupManagementView.AsQueryable();
        }

        public IQueryable<MessageGroupManagementView> MessageGroupManagementViewSql(Expression<Func<MessageGroupManagementView, bool>> expression)
        {
            return _context.MessageGroupManagementView.Where(expression);
        }

        public IQueryable<SchedulerActionPlanView> SchedulerActionPlanView()
        {
            return _context.SchedulerActionPlanView.AsQueryable();
        }

        public IQueryable<SchedulerActionPlanView> SchedulerActionPlanView(Expression<Func<SchedulerActionPlanView, bool>> expression)
        {
            return _context.SchedulerActionPlanView.Where(expression);
        }

        public IQueryable<SupporterListView> SupporterListView()
        {
            return _context.SupporterListView.AsQueryable();
        }

        public IQueryable<SupporterListView> SupporterListView(Expression<Func<SupporterListView, bool>> expression)
        {
            return _context.SupporterListView.Where(expression);
        }

        public IQueryable<SupportTicketingListView> SupportTicketingListView()
        {
            return _context.SupportTicketingListView.AsQueryable();
        }

        public IQueryable<SupportTicketingListView> SupportTicketingListView(Expression<Func<SupportTicketingListView, bool>> expression)
        {
            return _context.SupportTicketingListView.Where(expression);
        }

        public IQueryable<SystemFunctionWithTranslateView> SystemFunctionWithTranslateView()
        {
            return _context.SystemFunctionWithTranslateView.AsQueryable();
        }

        public IQueryable<SystemFunctionWithTranslateView> SystemFunctionWithTranslateView(Expression<Func<SystemFunctionWithTranslateView, bool>> expression)
        {
            return _context.SystemFunctionWithTranslateView.Where(expression);
        }

        public IQueryable<SystemHelpManagementView> SystemHelpManagementView()
        {
            return _context.SystemHelpManagementView.AsQueryable();
        }

        public IQueryable<SystemHelpManagementView> SystemHelpManagementView(Expression<Func<SystemHelpManagementView, bool>> expression)
        {
            return _context.SystemHelpManagementView.Where(expression);
        }

        public IQueryable<SystemSecurityRoutesView> SystemSecurityRoutesView()
        {
            return _context.SystemSecurityRoutesView.AsQueryable();
        }

        public IQueryable<SystemUserListView> SystemUserListView()
        {
            return _context.SystemUserListView.AsQueryable();
        }

        public IQueryable<UserSupportTicketingListView> UserSupportTicketingListView()
        {
            return _context.UserSupportTicketingListView.AsQueryable();
        }

        public IQueryable<UserSupportTicketingListView> UserSupportTicketingListView(Expression<Func<UserSupportTicketingListView, bool>> expression)
        {
            return _context.UserSupportTicketingListView.Where(expression);
        }
    }
}
