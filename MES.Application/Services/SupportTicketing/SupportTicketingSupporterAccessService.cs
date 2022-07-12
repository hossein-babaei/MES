using AutoMapper;
using MES.Application.Interfaces.SupportTicketing;
using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporterAccess;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.SupportTicketing;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using AutoMapper.QueryableExtensions;
using System.Collections.Generic;
using MES.Application.Library.ModelValidator;
using MES.Application.Library.GlobalSearch;

namespace MES.Application.Services.SupportTicketing
{
    public class SupportTicketingSupporterAccessService : Service<SupportTicketingSupporterAccess, SupportTicketingSupporterAccessViewModel, CreateSupportTicketingSupporterAccessCommand, EditSupportTicketingSupporterAccessCommand, DeleteSupportTicketingSupporterAccessCommand>, ISupportTicketingSupporterAccessService
    {
        private readonly IMapper _autoMapper;
        private readonly ISupportTicketingSupporterAccessRepository _repository;

        public SupportTicketingSupporterAccessService(ISupportTicketingSupporterAccessRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSupportTicketingSupporterAccessCommand(), new EditSupportTicketingSupporterAccessCommand(), new DeleteSupportTicketingSupporterAccessCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<List<SupportTicketingSupporterAccessViewModel>> GetByFunctionId(long functionId, long subModuleId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.FunctionId.Equals(functionId) && a.SubModuleId.Equals(subModuleId))
                .ProjectTo<SupportTicketingSupporterAccessViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
