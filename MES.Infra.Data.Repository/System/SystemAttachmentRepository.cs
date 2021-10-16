using MES.Domain.Interfaces.System;
using MES.Domain.Models.System;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.System
{
    public class SystemAttachmentRepository : Repository<SystemAttachment>, ISystemAttachmentRepository
    {
        public SystemAttachmentRepository(DbFactory dbFactory) : base(dbFactory, Validation) { }

        private static bool Validation()
        {
            return 1 == 1;
        }
    }
}
