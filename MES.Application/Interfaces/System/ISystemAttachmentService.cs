using MES.Application.ViewModels.System;
using MES.Domain.Commands.System.SystemAttachment;
using MES.Domain.Models.System;

namespace MES.Application.Interfaces.System
{
    public interface ISystemAttachmentService : IService<SystemAttachment, SystemAttachmentViewModel, CreateSystemAttachmentCommand, EditSystemAttachmentCommand, DeleteSystemAttachmentCommand>
    {
    }
}
