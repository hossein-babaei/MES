using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.Models;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemEnum;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemEnumService : Service<SystemEnum, SystemEnumViewModel, CreateSystemEnumCommand, EditSystemEnumCommand, DeleteSystemEnumCommand>, ISystemEnumService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemEnumRepository _repository;
        public SystemEnumService(ISystemEnumRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemEnumCommand(), new EditSystemEnumCommand(), new DeleteSystemEnumCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<List<EnumWithValueCollectionModel>> EnumWithValueCollection()
        {
            return await _repository.Get().Include(a => a.SystemEnumValues_EnumId).ProjectTo<EnumWithValueCollectionModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
