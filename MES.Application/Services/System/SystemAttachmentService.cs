using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.Library.Extensions;
using MES.Application.Library.PresentationNotifier;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemAttachment;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MES.Application.Library.ModelValidator;
using MES.Application.Library.GlobalSearch;

namespace MES.Application.Services.System
{
    public class SystemAttachmentService : Service<SystemAttachment, SystemAttachmentViewModel, CreateSystemAttachmentCommand, EditSystemAttachmentCommand, DeleteSystemAttachmentCommand>, ISystemAttachmentService
    {
        private readonly IMediatorHandler _bus;
        private readonly ISystemAttachmentRepository _repository;

        public SystemAttachmentService(ISystemAttachmentRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateSystemAttachmentCommand(), new EditSystemAttachmentCommand(), new DeleteSystemAttachmentCommand())
        {
            _bus = bus;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> CreateByFile(CreateSystemAttachmentViewModel item)
        {
            string extension = FileUploader.GetFileExtension(item.File);

            return await _bus.SendCommand(new CreateSystemAttachmentCommand
            {
                UploadedByUserId = item.UploadedByUserId,
                FileSize = item.File.Length.ToString(),
                FileName = item.File.FileName.Replace(extension, ""),
                FileExtension = extension,
                FileLocation = item.LocationPath.Replace(item.WebRootPath, "").Replace('\\', '/').Substring(1),
                Type = item.Type,
                RowId = item.RowId,
                Name = item.NewName,
                ModifiedDateTime = UnixTimestamp.ConvertFromUnixTimestamp(item.ModifiedDateTimeUnix)
            });
        }

        public async Task<List<string>> GetListOfIdsByListOfRowIds(List<string> rowIdList)
        {
            if (rowIdList.Any())
                return await _repository.Get().AsNoTracking().Where(a => rowIdList.Contains(a.RowId)).Select(a => a.Id.ToString()).ToListAsync();
            else
                return new List<string>();
        }

        public async Task<bool> CheckFileExist(IFormFile file, string webRootPath)
        {
            var items = await _repository.Get().AsNoTracking().Where(a => (a.FileName + a.FileExtension).Equals(file.FileName) && a.FileSize.Equals(file.Length.ToString())).ToListAsync();
            if (items.Any())
                foreach (var item in items)
                    if (FileUploader.CompareFiles(Path.Combine(webRootPath, item.FileLocation, item.Name), file))
                        return true;

            return false;
        }

        public async Task<string> FileIdAsStringByFile(IFormFile file)
        {
            return await _repository.Get().AsNoTracking().Where(a => (a.FileName + a.FileExtension).Equals(file.FileName) && a.FileSize.Equals(file.Length.ToString()))
                .Select(a => a.Id.ToString()).FirstOrDefaultAsync();
        }

        public async Task<bool> CheckFileExistByModifiedDate(IFormFile file, string modifiedDateTimeUnix)
        {
            var items = await _repository.Get().AsNoTracking().Where(a => (a.FileName + a.FileExtension).Equals(file.FileName) && a.FileSize.Equals(file.Length.ToString())).ToListAsync();
            if (items.Any())
                foreach (var item in items)
                    if (item.ModifiedDateTime.Equals(UnixTimestamp.ConvertFromUnixTimestamp(modifiedDateTimeUnix)))
                        return true;

            return false;
        }
    }
}
