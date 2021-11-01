using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemAttachment;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.System
{
    public class SystemAttachmentService : Service<SystemAttachment, SystemAttachmentViewModel, CreateSystemAttachmentCommand, EditSystemAttachmentCommand, DeleteSystemAttachmentCommand>, ISystemAttachmentService
    {
        private readonly ISystemAttachmentRepository _repository;

        public SystemAttachmentService(ISystemAttachmentRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemAttachmentCommand(), new EditSystemAttachmentCommand(), new DeleteSystemAttachmentCommand())
        {
            _repository = repository;
        }

        public async Task<List<string>> GetListOfIdsByListOfRowIds(List<string> rowIdList)
        {
            if (rowIdList.Any())
                return await _repository.Get().AsNoTracking().Where(a => rowIdList.Contains(a.RowId)).Select(a => a.Id.ToString()).ToListAsync();
            else
                return new List<string>();
        }
    }
}
