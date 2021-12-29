using MES.Application.Library.Enums;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemCompanySmsTemplate;
using MES.Domain.Models.System;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemCompanySmsTemplateService : IService<SystemCompanySmsTemplate, SystemCompanySmsTemplateViewModel, CreateSystemCompanySmsTemplateCommand, EditSystemCompanySmsTemplateCommand, DeleteSystemCompanySmsTemplateCommand>
    {
        public Task<string> GetTemplateCodeByType(long smsSettingId, SmsTemplateType templateType);
    }
}
