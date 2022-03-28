using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemNavigationMapIconGallery;
using MES.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using X.PagedList;

namespace MES.Application.Interfaces.System
{
    public interface ISystemNavigationMapIconGalleryService : IService<SystemNavigationMapIconGallery, SystemNavigationMapIconGalleryViewModel, CreateSystemNavigationMapIconGalleryCommand, EditSystemNavigationMapIconGalleryCommand, DeleteSystemNavigationMapIconGalleryCommand>
    {
        public Task<IPagedList<SystemNavigationMapIconGalleryViewModel>> GetAll(int pageNumber, int pageSize);
        public Task<IPagedList<SystemNavigationMapIconGalleryViewModel>> GetAll(PagedListRequestModel requestModel, string query);
        public Task<List<string>> IconNames();
    }
}
