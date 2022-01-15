using MES.Application.Library.Constants;
using MES.Domain.Base.Interfaces;
using MES.Infra.Data.MongoClient.Models;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Infra.Data.Base
{
    public class UnitOfWork : IUnitOfWork
    {
        private DbFactory _dbFactory;

        public UnitOfWork(DbFactory dbFactory)
        {
            _dbFactory = dbFactory;
        }

        public Task<int> CommitAsync()
        {
            _dbFactory.DbContext.ChangeTracker.DetectChanges();
            foreach (var change in _dbFactory.DbContext.ChangeTracker.Entries())
            {
                var entityName= change.Entity.GetType().Name;

                if (change.State == EntityState.Modified)
                {
                    var values = new List<LogUpdateFormData>();
                    foreach (var prop in change.OriginalValues.Properties)
                    {
                        var originalValue = change.OriginalValues[prop]?.ToString();
                        var currentValue = change.CurrentValues[prop]?.ToString();

                        values.Add(new LogUpdateFormData(prop.PropertyInfo.Name, originalValue, currentValue, originalValue != currentValue));
                    }

                    Log.ForContext("EventType", SystemLogEvents.UpdateItem)
                        .ForContext("FormData", values)
                        .Information("{@EntityName} Has Been Updated.", entityName);
                }
                else if (change.State == EntityState.Added)
                {
                    var values = new List<LogCreateFormData>();
                    foreach (var prop in change.CurrentValues.Properties)
                        values.Add(new LogCreateFormData(prop.PropertyInfo.Name, change.CurrentValues[prop]?.ToString()));

                    Log.ForContext("EventType", SystemLogEvents.AddItem)
                        .ForContext("FormData", values)
                        .Information("{@EntityName} Has Been Created.", entityName);
                }
                else if (change.State == EntityState.Deleted)
                {
                    var values = new List<LogDeleteFormData>();
                    foreach (var prop in change.CurrentValues.Properties)
                        values.Add(new LogDeleteFormData(prop.PropertyInfo.Name, change.CurrentValues[prop]?.ToString()));

                    Log.ForContext("EventType", SystemLogEvents.DeleteItem)
                        .ForContext("FormData", values)
                        .Information("{@EntityName} Has Been Deleted.", entityName);
                }
            }

            return _dbFactory.DbContext.SaveChangesAsync();
        }
    }
}
