using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemNavigationMapIconGallery;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemNavigationMapIconGalleryService : Service<SystemNavigationMapIconGallery, SystemNavigationMapIconGalleryViewModel, CreateSystemNavigationMapIconGalleryCommand, EditSystemNavigationMapIconGalleryCommand, DeleteSystemNavigationMapIconGalleryCommand>, ISystemNavigationMapIconGalleryService
    {
        ISystemNavigationMapIconGalleryRepository _repository;

        public SystemNavigationMapIconGalleryService(ISystemNavigationMapIconGalleryRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemNavigationMapIconGalleryCommand(), new EditSystemNavigationMapIconGalleryCommand(), new DeleteSystemNavigationMapIconGalleryCommand())
        {
            _repository = repository;
        }

        public async Task<List<string>> IconNames()
        {
            return await _repository.Get().Select(a => a.IconName).ToListAsync();
        }
    }
}
