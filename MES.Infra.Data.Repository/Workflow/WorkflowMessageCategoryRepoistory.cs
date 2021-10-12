using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.Workflow
{
    public class WorkflowMessageCategoryRepoistory : Repository<WorkflowMessageCategory>, IWorkflowMessageCategoryRepository
    {
        public WorkflowMessageCategoryRepoistory(DbFactory dbFactory) : base(dbFactory, Validation) { }

        private static bool Validation()
        {
            return 1 == 1;
        }
    }
}
