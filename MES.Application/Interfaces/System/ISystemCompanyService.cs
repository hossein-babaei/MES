using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemCompany;
using MES.Domain.Models.System;

namespace MES.Application.Interfaces.System
{
    public interface ISystemCompanyService : IService<SystemCompany, SystemCompanyViewModel,CreateSystemCompanyCommand, EditSystemCompanyCommand, DeleteSystemCompanyCommand>
    {
    }
}
