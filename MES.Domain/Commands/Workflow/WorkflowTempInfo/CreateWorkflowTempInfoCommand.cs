namespace MES.Domain.Commands.Workflow.WorkflowTempInfo
{
    public class CreateWorkflowTempInfoCommand : WorkflowTempInfoCommand
    {
        public CreateWorkflowTempInfoCommand()
        {

        }

        public CreateWorkflowTempInfoCommand(string dataRowId, long workflowProcessTemplateId, long workflowInfoId)
        {
            DataRowId = dataRowId;
            WorkflowInfoId = workflowInfoId;
            WorkflowProcessTemplateId = workflowProcessTemplateId;
        }
    }
}
