using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Enums;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemCompanyMailSetting;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemCompanyMailSettingService : Service<SystemCompanyMailSetting, SystemCompanyMailSettingViewModel, CreateSystemCompanyMailSettingCommand, EditSystemCompanyMailSettingCommand, DeleteSystemCompanyMailSettingCommand>, ISystemCompanyMailSettingService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemCompanyMailSettingRepository _repository;

        public SystemCompanyMailSettingService(ISystemCompanyMailSettingRepository repository, IMediatorHandler bus, IMapper autoMapper, IHttpContextAccessor httpContextAccessor, IMemoryCache memoryCache) : base(memoryCache, httpContextAccessor, repository, bus, autoMapper, new CreateSystemCompanyMailSettingCommand(), new EditSystemCompanyMailSettingCommand(), new DeleteSystemCompanyMailSettingCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<SystemCompanyMailSettingViewModel> GetSettingsByCompanyId(long companyId, SystemCompanyMailType type)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SystemCompanyMailSettingViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync(a => a.SystemCompanyId.Equals(companyId) && a.MailType.Equals(type));
        }
    }
}
