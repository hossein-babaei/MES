using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemCompanySmsTemplate;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;

namespace MES.Application.Services.System
{
    public class SystemCompanySmsTemplateService : Service<SystemCompanySmsTemplate, SystemCompanySmsTemplateViewModel, CreateSystemCompanySmsTemplateCommand, EditSystemCompanySmsTemplateCommand, DeleteSystemCompanySmsTemplateCommand>, ISystemCompanySmsTemplateService
    {
        public SystemCompanySmsTemplateService(ISystemCompanySmsTemplateRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemCompanySmsTemplateCommand(), new EditSystemCompanySmsTemplateCommand(), new DeleteSystemCompanySmsTemplateCommand())
        {
        }
    }
}
