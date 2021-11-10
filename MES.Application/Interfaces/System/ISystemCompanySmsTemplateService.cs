using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemCompanySmsTemplate;
using MES.Domain.Models.System;

namespace MES.Application.Interfaces.System
{
    public interface ISystemCompanySmsTemplateService : IService<SystemCompanySmsTemplate, SystemCompanySmsTemplateViewModel, CreateSystemCompanySmsTemplateCommand, EditSystemCompanySmsTemplateCommand, DeleteSystemCompanySmsTemplateCommand>
    {
    }
}
