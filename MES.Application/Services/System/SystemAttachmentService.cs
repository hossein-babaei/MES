using AutoMapper;
using MES.Application.Interfaces.System;
using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemAttachment;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;

namespace MES.Application.Services.System
{
    public class SystemAttachmentService : Service<SystemAttachment, SystemAttachmentViewModel, CreateSystemAttachmentCommand, EditSystemAttachmentCommand, DeleteSystemAttachmentCommand>, ISystemAttachmentService
    {
        public SystemAttachmentService(ISystemAttachmentRepository repository, IMediatorHandler bus, IMapper autoMapper) : base(repository, bus, autoMapper, new CreateSystemAttachmentCommand(), new EditSystemAttachmentCommand(), new DeleteSystemAttachmentCommand())
        {

        }
    }
}
