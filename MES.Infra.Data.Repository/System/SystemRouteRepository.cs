using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.DirectCommands.System.SystemRoute;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;
using System.Collections.Generic;
using System.Linq;

namespace MES.Infra.Data.Repository.System
{
    public class SystemRouteRepository : Repository<SystemRoute>, ISystemRouteRepository
    {
        private readonly IMapper _autoMapper;

        public SystemRouteRepository(DbFactory dbFactory, IMapper autoMapper) : base(dbFactory) 
        { 
            _validation = Validation;
            _autoMapper = autoMapper;
        }

        public IQueryable<SystemRouteWithFunctionCommand> RouteWithFunction()
        {
            var db = _dbFactory.DbContext;
            return db.SystemSecurityRoutesView.ProjectTo<SystemRouteWithFunctionCommand>(_autoMapper.ConfigurationProvider);
        }

        private List<PresentationNotifierModel> Validation(CommandType commandType, SystemRoute systemRoute)
        {
          return new List<PresentationNotifierModel>();
        }
    }
}
