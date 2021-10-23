using MES.Application.Library.Enums;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.Workflow
{
    public class WorkflowInfoRepository : Repository<WorkflowInfo>, IWorkflowInfoRepository
    {
        public WorkflowInfoRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, WorkflowInfo workflowInfo)
        {
           return true;
        }
    }
}
