using MES.Domain.Base.Interfaces;
using MES.Domain.DirectCommands.Workflow.WorkflowStep;
using MES.Domain.Models.Workflow;
using System.Linq;

namespace MES.Domain.Interfaces.Workflow
{
    public interface IWorkflowStepRepository : IRepository<WorkflowStep>
    {
        public IQueryable<MakeCategoryFromFunctionsCommand> MakeCategoryFromFunctions(string receiverUserId);
        public IQueryable<WorkflowStepDiagramCommand> WorkflowStepDiagrams(string messageRowId);
    }
}
