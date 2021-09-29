using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemHelpService 
        //: ISystemHelpService
    {
        //private readonly ISystemHelpRepository _repository;
        //private readonly IMapper _autoMapper;

        //public SystemHelpService(ISystemHelpRepository repository, IMapper autoMapper)
        //{
        //    _repository = repository;
        //    _autoMapper = autoMapper;
        //}

        //public async Task<IEnumerable<SystemHelpViewModel>> GetSystemHelps()
        //{
        //    return await _repository.Get().AsNoTracking().ProjectTo<SystemHelpViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        //}

        //public async Task<List<TemplateSystemHelpVM>> GetSystemHelpVMs()
        //{
        //    return await _repository.Get().AsNoTracking().ProjectTo<TemplateSystemHelpVM>(_autoMapper.ConfigurationProvider).ToListAsync();
        //}
    }
}
