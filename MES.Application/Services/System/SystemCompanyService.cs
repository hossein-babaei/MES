using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemCompany;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;

namespace MES.Application.Services.System
{
    public class SystemCompanyService : Service<SystemCompany, SystemCompanyViewModel, CreateSystemCompanyCommand, EditSystemCompanyCommand, DeleteSystemCompanyCommand>, ISystemCompanyService
    {
        public SystemCompanyService(ISystemCompanyRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemCompanyCommand(), new EditSystemCompanyCommand(), new DeleteSystemCompanyCommand())
        {
        }
    }
}
