using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemCompanySmsSetting;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;

namespace MES.Application.Services.System
{
    public class SystemCompanySmsSettingService : Service<SystemCompanySmsSetting, SystemCompanySmsSettingViewModel, CreateSystemCompanySmsSettingCommand, EditSystemCompanySmsSettingCommand, DeleteSystemCompanySmsSettingCommand>, ISystemCompanySmsSettingService
    {
        public SystemCompanySmsSettingService(ISystemCompanySmsSettingRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemCompanySmsSettingCommand(), new EditSystemCompanySmsSettingCommand(), new DeleteSystemCompanySmsSettingCommand())
        {
        }
    }
}
