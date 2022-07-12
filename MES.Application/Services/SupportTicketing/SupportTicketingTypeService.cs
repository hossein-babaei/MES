using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.SupportTicketing;
using MES.Application.Library.Extenstions;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.SupportTicketing;
using MES.Domain.Commands.SupportTicketing.SupportTicketingType;
using MES.Domain.Commands.SupportTicketing.SupportTicketingType.Custom;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Helpers;
using MES.Domain.Interfaces.SupportTicketing;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Services.SupportTicketing
{
    public class SupportTicketingTypeService : Service<SupportTicketingType, SupportTicketingTypeViewModel, CreateSupportTicketingTypeCommand, EditSupportTicketingTypeCommand, DeleteSupportTicketingTypeCommand>, ISupportTicketingTypeService
    {
        private readonly IMediatorHandler _bus;
        private readonly IMapper _autoMapper;
        private readonly ISupportTicketingTypeRepository _repository;
        private readonly IGlobalSearchService _globalSearchService;

        public SupportTicketingTypeService(ISupportTicketingTypeRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSupportTicketingTypeCommand(), new EditSupportTicketingTypeCommand(), new DeleteSupportTicketingTypeCommand())
        {
            _bus = bus;
            _autoMapper = autoMapper;
            _repository = repository;
            _globalSearchService = globalSearchService;
        }

        public async Task<List<PresentationNotifierModel>> DropType(string rowId)
        {
            return await _bus.SendCommand(new DropTypeCommand
            {
                RowId = rowId
            });
        }

        public async Task<IPagedList<SupportTicketingTypeViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().Where(a => !a.ValidTo.HasValue)
                .ProjectTo<SupportTicketingTypeViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Title).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SupportTicketingTypeViewModel>> GetAll(PagedListRequestModel requestModel)
        {
            return await _repository.Get(_globalSearchService.MakeExpression<SupportTicketingType>(requestModel, nameof(SupportTicketingType.Id), "desc")).AsNoTracking().Where(a => !a.ValidTo.HasValue)
                .ProjectTo<SupportTicketingTypeViewModel>(_autoMapper.ConfigurationProvider).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<string> GetDefaultMessage(long id)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.Id.Equals(id)).Select(a => a.DefaultMessage).FirstAsync();
        }

        public async Task<List<SupportTicketingTypeViewModel>> GetValidTypes()
        {
            return await _repository.Get().AsNoTracking().Where(a => !a.ValidTo.HasValue).ProjectTo<SupportTicketingTypeViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
