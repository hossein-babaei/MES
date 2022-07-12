using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemMail;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;

namespace MES.Application.Services.System
{
    public class SystemMailService : Service<SystemMail, SystemMailViewModel, CreateSystemMailCommand, EditSystemMailCommand, DeleteSystemMailCommand>, ISystemMailService
    {
        public SystemMailService(ISystemMailRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemMailCommand(), new EditSystemMailCommand(), new DeleteSystemMailCommand())
        {
        }
    }
}
