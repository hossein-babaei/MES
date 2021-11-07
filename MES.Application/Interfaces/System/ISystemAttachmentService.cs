using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemAttachment;
using MES.Domain.Models.System;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MES.Application.Interfaces.System
{
    public interface ISystemAttachmentService : IService<SystemAttachment, SystemAttachmentViewModel, CreateSystemAttachmentCommand, EditSystemAttachmentCommand, DeleteSystemAttachmentCommand>
    {
        Task<List<PresentationNotifierModel>> CreateByFile(CreateSystemAttachmentViewModel item);
        Task<List<string>> GetListOfIdsByListOfRowIds(List<string> RowIdList);
        Task<bool> CheckFileExist(IFormFile file, string webRootPath);
        Task<bool> CheckFileExistByModifiedDate(IFormFile file, string modifiedDateTimeUnix);
        Task<string> FileIdAsStringByFile(IFormFile file);
    }
}
