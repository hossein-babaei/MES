using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemTranslateService : IService<SystemTranslate, SystemTranslateViewModel, CreateSystemTranslateCommand, EditSystemTranslateCommand>
    {
        Task<List<SystemTranslateViewModel>> GetSystemTranslates(List<long> systemTranslateIdList);
        Task<List<TemplateSystemTranslateVM>> GetSystemTranslatesVM();
    }
}
