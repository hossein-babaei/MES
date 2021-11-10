using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemCompanySmsSetting;
using MES.Domain.Models.System;

namespace MES.Application.Interfaces.System
{
    public interface ISystemCompanySmsSettingService : IService<SystemCompanySmsSetting, SystemCompanySmsSettingViewModel, CreateSystemCompanySmsSettingCommand, EditSystemCompanySmsSettingCommand,DeleteSystemCompanySmsSettingCommand>
    {
    }
}
