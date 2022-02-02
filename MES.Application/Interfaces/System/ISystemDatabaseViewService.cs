using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemDatabaseView;
using MES.Domain.Models.System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemDatabaseViewService : IService<SystemDatabaseView, SystemDatabaseViewViewModel, CreateSystemDatabaseViewCommand, EditSystemDatabaseViewCommand, DeleteSystemDatabaseViewCommand>
    {
        Task<List<PresentationNotifierModel>> UpdateMongoDbViews();
    }
}
