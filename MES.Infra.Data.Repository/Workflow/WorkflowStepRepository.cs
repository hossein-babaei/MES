using MES.Application.Library.Enums;
using MES.Domain.DirectCommands.Workflow.WorkflowStep;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;
using MES.Infra.Data.Base;
using System.Linq;

namespace MES.Infra.Data.Repository.Workflow
{
    public class WorkflowStepRepository : Repository<WorkflowStep>, IWorkflowStepRepository
    {
        public WorkflowStepRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        public IQueryable<MakeCategoryFromFunctionsCommand> MakeCategoryFromFunctions(string receiverUserId)
        {
            var db = _dbFactory.DbContext;

            return from a in db.WorkflowMessage
                   join b in db.WorkflowRecipient on a.Id equals b.MessageId
                   join c in db.WorkflowStep on a.WorkflowStepId equals c.Id
                   join d in db.SystemFunction on c.FunctionId equals d.Id
                   where b.ReceiverUserId.Equals(receiverUserId)
                   orderby d.Name ascending
                   select new MakeCategoryFromFunctionsCommand
                   {
                       FunctionName = d.Name,
                       FunctionRowId = d.RowId
                   };
        }

        private bool Validation(CommandType commandType, WorkflowStep workflowStep)
        {
           return true;
        }
    }
}
