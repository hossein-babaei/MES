using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemHelp;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace MES.Application.Services.System
{
    public class SystemHelpService : Service<SystemHelp, SystemHelpViewModel, CreateSystemHelpCommand, EditSystemHelpCommand, DeleteSystemHelpCommand>, ISystemHelpService
    {
        private readonly ISystemHelpRepository _repository;
        private readonly IMapper _autoMapper;

        public SystemHelpService(ISystemHelpRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemHelpCommand(),new EditSystemHelpCommand(), new DeleteSystemHelpCommand())
        {
            _repository = repository;
            _autoMapper = autoMapper;
        }

        public async Task<List<SystemHelpViewModel>> Get(List<long> systemHelpIdList)
        {
            return await _repository.Get().AsNoTracking().Where(a => systemHelpIdList.Contains(a.Id)).ProjectTo<SystemHelpViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }

        public async Task<List<TemplateSystemHelpVM>> GetSystemHelpVMs()
        {
            return await _repository.Get().AsNoTracking().ProjectTo<TemplateSystemHelpVM>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
