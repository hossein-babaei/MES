using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Services.System
{
    public class SystemLanguageService
    //    : ISystemLanguageService
    {
        //    private readonly ISystemLanguageRepository _repository;
        //    private readonly IMapper _autoMapper;

        //    public SystemLanguageService(ISystemLanguageRepository repository, IMapper autoMapper)
        //    {
        //        _repository = repository;
        //        _autoMapper = autoMapper;
        //    }

        //    public async Task<SystemLanguageViewModel> Find(long id)
        //    {
        //        return await _repository.GetSystemLanguages().ProjectTo<SystemLanguageViewModel>(_autoMapper.ConfigurationProvider).AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(id));
        //    }

        //    public async Task<SystemLanguageViewModel> Find(string rowId)
        //    {
        //        return await _repository.GetSystemLanguages().ProjectTo<SystemLanguageViewModel>(_autoMapper.ConfigurationProvider).AsNoTracking().FirstOrDefaultAsync(a => a.RowId.Equals(rowId));
        //    }

        //    public async Task<IEnumerable<SystemLanguageViewModel>> GetSystemLanguages()
        //    {
        //        return await _repository.GetSystemLanguages().ProjectTo<SystemLanguageViewModel>(_autoMapper.ConfigurationProvider).AsNoTracking().ToListAsync();
        //    }

        //    public async Task<IPagedList<SystemLanguageViewModel>> GetSystemLanguages(int pageNumber, int pageSize)
        //    {
        //        return await _repository.GetSystemLanguages().ProjectTo<SystemLanguageViewModel>(_autoMapper.ConfigurationProvider).AsNoTracking().ToPagedListAsync(pageNumber, pageSize);
        //    }
    }
}
