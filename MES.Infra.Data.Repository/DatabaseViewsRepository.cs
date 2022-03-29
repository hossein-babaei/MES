using MES.Domain.Interfaces;
using MES.Domain.Views;
using MES.Infra.Data.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq;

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

        public IQueryable<MessageGroupManagementView> MessageGroupManagementViewSql(string query)
        {
            return _context.MessageGroupManagementView.FromSqlRaw(query);
        }

        public IQueryable<SchedulerActionPlanView> SchedulerActionPlanView()
        {
            return _context.SchedulerActionPlanView.AsQueryable();
        }

        public IQueryable<SchedulerActionPlanView> SchedulerActionPlanView(string query)
        {
            return _context.SchedulerActionPlanView.FromSqlRaw(query);
        }

        public IQueryable<SystemFunctionWithTranslateView> SystemFunctionWithTranslateView()
        {
            return _context.SystemFunctionWithTranslateView.AsQueryable();
        }

        public IQueryable<SystemFunctionWithTranslateView> SystemFunctionWithTranslateView(string query)
        {
            return _context.SystemFunctionWithTranslateView.FromSqlRaw(query);
        }

        public IQueryable<SystemHelpManagementView> SystemHelpManagementView()
        {
            return _context.SystemHelpManagementView.AsQueryable();
        }

        public IQueryable<SystemHelpManagementView> SystemHelpManagementView(string query)
        {
            return _context.SystemHelpManagementView.FromSqlRaw(query);
        }

        public IQueryable<SystemSecurityRoutesView> SystemSecurityRoutesView()
        {
            return _context.SystemSecurityRoutesView.AsQueryable();
        }

        public IQueryable<SystemUserListView> SystemUserListView()
        {
            return _context.SystemUserListView.AsQueryable();
        }
    }
}
