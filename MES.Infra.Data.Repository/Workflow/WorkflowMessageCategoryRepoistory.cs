using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;
using MES.Infra.Data.Base;
using System.Collections.Generic;

namespace MES.Infra.Data.Repository.Workflow
{
    public class WorkflowMessageCategoryRepoistory : Repository<WorkflowMessageCategory>, IWorkflowMessageCategoryRepository
    {
        public WorkflowMessageCategoryRepoistory(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private List<PresentationNotifierModel> Validation(CommandType commandType, WorkflowMessageCategory workflowMessageCategory)
        {
          return new List<PresentationNotifierModel>();
        }
    }
}
