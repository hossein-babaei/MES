using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemNavigationMapIconGallery;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemNavigationMapIconGalleryService : IService<SystemNavigationMapIconGallery, SystemNavigationMapIconGalleryViewModel, CreateSystemNavigationMapIconGalleryCommand, EditSystemNavigationMapIconGalleryCommand, DeleteSystemNavigationMapIconGalleryCommand>
    {
        public Task<List<string>> IconNames();
    }
}
