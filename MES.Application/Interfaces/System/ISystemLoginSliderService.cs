using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemLoginSliderService : IService<SystemLoginSlider, SystemLoginSliderViewModel, CreateSystemTranslateCommand, EditSystemTranslateCommand, DeleteSystemTranslateCommand>
    {
        public Task<bool> Any(long languageId);
        public Task<bool> Any(long id, int sequence, long languageId);
        public Task<int> MaxSequence(long languageId);
        public Task<List<SystemLoginSliderViewModel>> GetByLanguageId(long languageId);
    }
}
