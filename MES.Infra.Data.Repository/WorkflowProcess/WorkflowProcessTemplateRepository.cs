using MES.Application.Library.Enums;
using MES.Domain.Interfaces.WorkflowProcess;
using MES.Domain.Models.WorkflowProcess;
using MES.Infra.Data.Base;

namespace MES.Infra.Data.Repository.WorkflowProcess
{
    public class WorkflowProcessTemplateRepository : Repository<WorkflowProcessTemplate>, IWorkflowProcessTemplateRepository
    {
        public WorkflowProcessTemplateRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private bool Validation(CommandType commandType, WorkflowProcessTemplate WorkflowProcessTemplate)
        {
            return true;
        }
    }
}
