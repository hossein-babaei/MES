using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemCompanySmsSetting;
using MES.Domain.Models.System;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemCompanySmsSettingService : IService<SystemCompanySmsSetting, SystemCompanySmsSettingViewModel, CreateSystemCompanySmsSettingCommand, EditSystemCompanySmsSettingCommand,DeleteSystemCompanySmsSettingCommand>
    {
        public Task<SystemCompanySmsCredentialsViewModel> GetDefaultCredentialsByCompanyId(long companyId);
    }
}
