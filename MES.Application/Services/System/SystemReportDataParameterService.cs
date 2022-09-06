using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.System;
using MES.Application.Library.Extensions;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemReportDataParameter;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;
using System.Linq;
using X.PagedList;
using MES.Application.Library.GlobalSearch;
using System.Collections.Generic;
using System.Globalization;
using System;

namespace MES.Application.Services.System
{
    public class SystemReportDataParameterService : Service<SystemReportDataParameter, SystemReportDataParameterViewModel, CreateSystemReportDataParameterCommand, EditSystemReportDataParameterCommand, DeleteSystemReportDataParameterCommand>, ISystemReportDataParameterService
    {
        private readonly IMapper _autoMapper;
        private readonly ISystemReportDataParameterRepository _repository;
        private readonly ISystemReportParameterRepository _systemReportParameterRepository;
        private readonly ISystemReportRepository _systemReportRepository;

        public SystemReportDataParameterService(ISystemReportDataParameterRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService, ISystemReportParameterRepository systemReportParameterRepository, ISystemReportRepository systemReportRepository) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemReportDataParameterCommand(), new EditSystemReportDataParameterCommand(), new DeleteSystemReportDataParameterCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
            _systemReportParameterRepository = systemReportParameterRepository;
            _systemReportRepository = systemReportRepository;
        }

        public async Task<IPagedList<SystemReportDataParameterViewModel>> GetAll(int pageNumber, int pageSize)
        {
            return await _repository.Get().AsNoTracking().ProjectTo<SystemReportDataParameterViewModel>(_autoMapper.ConfigurationProvider).OrderByDescending(a => a.Id).ToPagedListAsync(pageNumber, pageSize);
        }

        public async Task<IPagedList<SystemReportDataParameterViewModel>> GetAll(PagedListRequestModel requestModel, string query)
        {
            return await _repository.RawSql(query).AsNoTracking()
                .ProjectTo<SystemReportDataParameterViewModel>(_autoMapper.ConfigurationProvider).OrderBy(requestModel.SortBy, requestModel.SortType).ToPagedListAsync(requestModel);
        }

        public async Task<List<SystemReportDataParameterDetailViewModel>> GetReportDataParamterList(long reportId, long queryDataId)
        {
            if (!await _systemReportRepository.Get().AnyAsync(a => a.Id.Equals(reportId) && a.SystemReportQueryDataId.Equals(queryDataId)))
                return new List<SystemReportDataParameterDetailViewModel>();

            return await ProcessReportDataParameterList(reportId);
        }

        public async Task<List<SystemReportDataParameterDetailViewModel>> GetReportDataParamterList(long reportId, string storedProcedureName)
        {
            if (!await _systemReportRepository.Get().AnyAsync(a => a.Id.Equals(reportId) && a.StoredProcedureName.Equals(storedProcedureName)))
                return new List<SystemReportDataParameterDetailViewModel>();

            return await ProcessReportDataParameterList(reportId);
        }

        private async Task<List<SystemReportDataParameterDetailViewModel>> ProcessReportDataParameterList(long reportId)
        {
            var data = await _repository.Get().Include(a => a.SystemReportParameter).Where(a => a.SystemReportId.Equals(reportId))
                            .ProjectTo<SystemReportDataParameterDetailViewModel>(_autoMapper.ConfigurationProvider).OrderBy(a => a.Sequence).ToListAsync();

            //date conversion
            if (CultureInfo.CurrentCulture.Name == "fa-IR")
            {
                foreach (var item in data.Where(a => !a.SystemicValueId.HasValue && !string.IsNullOrWhiteSpace(a.DefaultValue)))
                {
                    var parameterType = await _systemReportParameterRepository.Get().AsNoTracking().Where(a => a.Id.Equals(item.SystemReportParameterId)).Select(a => a.ParameterType).FirstAsync();
                    if (parameterType == Library.Enums.SystemReportParameterType.Datepicker)
                    {
                        var dateStringArr = item.DefaultValue.Split('/');
                        var date = new DateTime(Convert.ToInt32(dateStringArr[0]), Convert.ToInt32(dateStringArr[1]), Convert.ToInt32(dateStringArr[2]), 0, 0, 0, 0);
                        item.DefaultValue = date.ToString("yyyy/MM/dd");
                    }
                }
            }

            return data;
        }
    }
}
