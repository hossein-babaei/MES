using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemCompanySmsSetting;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using AutoMapper.QueryableExtensions;
using MES.Application.Library.ModelValidator;
using MES.Application.Library.GlobalSearch;

namespace MES.Application.Services.System
{
    public class SystemCompanySmsSettingService : Service<SystemCompanySmsSetting, SystemCompanySmsSettingViewModel, CreateSystemCompanySmsSettingCommand, EditSystemCompanySmsSettingCommand, DeleteSystemCompanySmsSettingCommand>, ISystemCompanySmsSettingService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemCompanySmsSettingRepository _repository;

        public SystemCompanySmsSettingService(ISystemCompanySmsSettingRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemCompanySmsSettingCommand(), new EditSystemCompanySmsSettingCommand(), new DeleteSystemCompanySmsSettingCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<SystemCompanySmsCredentialsViewModel> GetDefaultCredentialsByCompanyId(long companyId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.IsActive && a.SystemCompanyId.Equals(companyId) && a.IsDefault).ProjectTo<SystemCompanySmsCredentialsViewModel>(_autoMapper.ConfigurationProvider).FirstOrDefaultAsync();
        }
    }
}
