using MES.Application.Library.Enums;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.Workflow
{
    public class WorkflowRecipientRepository : Repository<WorkflowRecipient>, IWorkflowRecipientRepository
    {
        public WorkflowRecipientRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, WorkflowRecipient workflowRecipient)
        {
           return true;
        }
    }
}
