using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemCompanySmsTemplate;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemCompanySmsTemplateService : Service<SystemCompanySmsTemplate, SystemCompanySmsTemplateViewModel, CreateSystemCompanySmsTemplateCommand, EditSystemCompanySmsTemplateCommand, DeleteSystemCompanySmsTemplateCommand>, ISystemCompanySmsTemplateService
    {
        private readonly ISystemCompanySmsTemplateRepository _repository;

        public SystemCompanySmsTemplateService(ISystemCompanySmsTemplateRepository repository, IMediatorHandler bus, IMapper autoMapper, IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache) : base(memoryCache, httpContextAccessor, repository, bus, autoMapper, new CreateSystemCompanySmsTemplateCommand(), new EditSystemCompanySmsTemplateCommand(), new DeleteSystemCompanySmsTemplateCommand())
        {
            _repository = repository;
        }

        public async Task<string> GetTemplateCodeByType(long smsSettingId, SmsTemplateType templateType)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.SystemCompanySmsSettingId.Equals(smsSettingId) && a.TemplateType.Equals(templateType)).Select(a => a.SmsTemplate).FirstOrDefaultAsync();
        }
    }
}
