using MES.Application.Library.Enums;
using MES.Domain.Base.Interfaces;
using MES.Infra.Data.MongoClient.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Serilog;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MES.Infra.Data.Base
{
    public class UnitOfWork : IUnitOfWork
    {
        private DbFactory _dbFactory;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public UnitOfWork(DbFactory dbFactory, IHttpContextAccessor httpContextAccessor)
        {
            _dbFactory = dbFactory;
            _httpContextAccessor = httpContextAccessor;
        }

        public Task<int> CommitAsync()
        {
            string userId = _httpContextAccessor.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
           // _dbFactory.DbContext.ChangeTracker.DetectChanges();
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

                    Log.ForContext("EventType", (int)SystemLogEventType.UpdateItem)
                        .ForContext("UpdateFormData", values, true)
                        .ForContext("UserId", userId)
                        .Information("{@EntityName} Has Been Updated.", entityName);
                }
                else if (change.State == EntityState.Added)
                {
                    var values = new List<LogCreateFormData>();
                    foreach (var prop in change.CurrentValues.Properties)
                        values.Add(new LogCreateFormData(prop.PropertyInfo.Name, change.CurrentValues[prop]?.ToString()));

                    Log.ForContext("EventType", (int)SystemLogEventType.AddItem)
                        .ForContext("CreateFormData", values, true)
                        .ForContext("UserId", userId)
                        .Information("{@EntityName} Has Been Created.", entityName);
                }
                else if (change.State == EntityState.Deleted)
                {
                    var values = new List<LogDeleteFormData>();
                    foreach (var prop in change.CurrentValues.Properties)
                        values.Add(new LogDeleteFormData(prop.PropertyInfo.Name, change.CurrentValues[prop]?.ToString()));

                    Log.ForContext("EventType", (int)SystemLogEventType.DeleteItem)
                        .ForContext("DeleteFormData", values, true)
                        .ForContext("UserId", userId)
                        .Information("{@EntityName} Has Been Deleted.", entityName);
                }
            }

            return _dbFactory.DbContext.SaveChangesAsync();
        }
    }
}
