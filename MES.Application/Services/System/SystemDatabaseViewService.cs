using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemDatabaseView;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemDatabaseViewService : Service<SystemDatabaseView, SystemDatabaseViewViewModel, CreateSystemDatabaseViewCommand, EditSystemDatabaseViewCommand, DeleteSystemDatabaseViewCommand>, ISystemDatabaseViewService
    {
        private readonly ISystemDatabaseViewRepository _repository;

        public SystemDatabaseViewService(ISystemDatabaseViewRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemDatabaseViewCommand(), new EditSystemDatabaseViewCommand(), new DeleteSystemDatabaseViewCommand())
        {
            _repository = repository;
        }

        public Task<List<PresentationNotifierModel>> UpdateMongoDbViews()
        {
            throw new global::System.NotImplementedException();
        }
    }
}
