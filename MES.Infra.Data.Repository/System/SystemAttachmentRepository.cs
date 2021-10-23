using MES.Application.Library.Enums;
using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.System
{
    public class SystemAttachmentRepository : Repository<SystemAttachment>, ISystemAttachmentRepository
    {
        public SystemAttachmentRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, SystemAttachment systemAttachment)
        {
           return true;
        }
    }
}
