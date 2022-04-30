using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;
using MES.Infra.Data.Base;
using System.Collections.Generic;

namespace MES.Infra.Data.Repository.Workflow
{
    public class WorkflowRecipientRepository : Repository<WorkflowRecipient>, IWorkflowRecipientRepository
    {
        public WorkflowRecipientRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private List<PresentationNotifierModel> Validation(CommandType commandType, WorkflowRecipient workflowRecipient)
        {
          return new List<PresentationNotifierModel>();
        }
    }
}
