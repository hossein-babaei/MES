using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemDatabaseView;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using MES.Infra.Data.MongoClient;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemDatabaseViewService : Service<SystemDatabaseView, SystemDatabaseViewViewModel, CreateSystemDatabaseViewCommand, EditSystemDatabaseViewCommand, DeleteSystemDatabaseViewCommand>, ISystemDatabaseViewService
    {
        private readonly IMediatorHandler _bus;
        private readonly ISystemDatabaseViewRepository _repository;

        public SystemDatabaseViewService(ISystemDatabaseViewRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemDatabaseViewCommand(), new EditSystemDatabaseViewCommand(), new DeleteSystemDatabaseViewCommand())
        {
            _bus = bus;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> UpdateMongoDbViews()
        {
            var result = new List<PresentationNotifierModel>();
            var mongoDriver = new MongoDriver();
            var mongoViews = MongoViews.LogMonitor_View();

            var currentViews = await _repository.Get().AsNoTracking().Where(a => a.ViewType == Library.Enums.SystemDatabaseViewType.MongoDB).ToListAsync();
            var viewsToCreate = mongoViews.Where(a => !currentViews.Select(a => a.ViewName).Contains(a.Name)).ToList();
            var viewsToDelete = currentViews.Where(a => !mongoViews.Select(a => a.Name).Contains(a.ViewName)).ToList();
            var viewsToUpdate = currentViews.Where(a => mongoViews.Select(a => a.Name).Contains(a.ViewName)).ToList();

            if (viewsToCreate.Any())
                foreach (var item in viewsToCreate)
                    result.AddRange(await _bus.SendCommand(new CreateSystemDatabaseViewCommand(item.Name, item.Command.ToJson(), Library.Enums.SystemDatabaseViewType.MongoDB)));

            if (viewsToDelete.Any())
                foreach (var item in viewsToDelete)
                    result.AddRange(await _bus.SendCommand(new DeleteSystemDatabaseViewCommand(item.Id)));

            if (viewsToUpdate.Any())
                foreach (var item in viewsToUpdate)
                    result.AddRange(await _bus.SendCommand(new EditSystemDatabaseViewCommand(item.Id, item.ViewName, mongoViews.Single(a => a.Name.Equals(item.ViewName)).Command.ToJson(), Library.Enums.SystemDatabaseViewType.MongoDB)));

            return result;
        }
    }
}
