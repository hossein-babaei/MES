using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemNavigationMapType;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemNavigationMapTypeService : Service<SystemNavigationMapType, SystemNavigationMapTypeViewModel, CreateSystemNavigationMapTypeCommand, EditSystemNavigationMapTypeCommand, DeleteSystemNavigationMapTypeCommand>, ISystemNavigationMapTypeService
    {
        private readonly ISystemNavigationMapTypeRepository _repository;

        public SystemNavigationMapTypeService(ISystemNavigationMapTypeRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemNavigationMapTypeCommand(), new EditSystemNavigationMapTypeCommand(), new DeleteSystemNavigationMapTypeCommand())
        {
            _repository = repository;
        }

        public async Task<long> GetIdByRowId(string rowId)
        {
            return await _repository.Get().AsNoTracking().Where(a => a.RowId.Equals(rowId)).Select(a => a.Id).SingleAsync();
        }

        public async Task<string> GetSystemicNavigationMapTypeRowId()
        {
            return await _repository.Get().AsNoTracking().Where(a => a.IsSystemic).Select(a => a.RowId).SingleAsync();
        }
    }
}
