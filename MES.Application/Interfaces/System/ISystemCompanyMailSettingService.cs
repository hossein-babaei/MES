using MES.Application.Library.Enums;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemCompanyMailSetting;
using MES.Domain.Models.System;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemCompanyMailSettingService : IService<SystemCompanyMailSetting, SystemCompanyMailSettingViewModel, CreateSystemCompanyMailSettingCommand, EditSystemCompanyMailSettingCommand, DeleteSystemCompanyMailSettingCommand>
    {
        Task<SystemCompanyMailSettingViewModel> GetSettingsByCompanyId(long companyId, SystemCompanyMailType type);
    }
}
