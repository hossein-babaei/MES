using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Extenstions;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemNavigationMapIconGallery;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Services.System
{
    public class SystemNavigationMapIconGalleryService : Service<SystemNavigationMapIconGallery, SystemNavigationMapIconGalleryViewModel, CreateSystemNavigationMapIconGalleryCommand, EditSystemNavigationMapIconGalleryCommand, DeleteSystemNavigationMapIconGalleryCommand>, ISystemNavigationMapIconGalleryService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemNavigationMapIconGalleryRepository _repository;

        public SystemNavigationMapIconGalleryService(ISystemNavigationMapIconGalleryRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemNavigationMapIconGalleryCommand(), new EditSystemNavigationMapIconGalleryCommand(), new DeleteSystemNavigationMapIconGalleryCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<IPagedList<SystemNavigationMapIconGalleryViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SystemNavigationMapIconGalleryViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.Id).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemNavigationMapIconGalleryViewModel>> GetAll(PagedListRequestModel requestModel, string query)
        {
            return await _repository.RawSql(query).AsNoTracking().ProjectTo<SystemNavigationMapIconGalleryViewModel>(_autoMapper.ConfigurationProvider)
                .OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<List<string>> IconNames()
        {
            return await _repository.Get().Select(a => a.IconName).ToListAsync();
        }
    }
}
