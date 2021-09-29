
using MES.Infra.Data.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace MES.Infra.Data.Base
{
    public class DbFactory : IDisposable
    {
        private bool _disposed;
        private Func<ApplicationDbContext> _instanceFunc;
        private ApplicationDbContext _dbContext;
        public ApplicationDbContext DbContext => _dbContext ?? (_dbContext = _instanceFunc.Invoke());

        public DbFactory(Func<ApplicationDbContext> dbContextFactory)
        {
            _instanceFunc = dbContextFactory;
        }

        public void Dispose()
        {
            if (!_disposed && _dbContext != null)
            {
                _disposed = true;
                _dbContext.Dispose();
            }
        }
    }
}
