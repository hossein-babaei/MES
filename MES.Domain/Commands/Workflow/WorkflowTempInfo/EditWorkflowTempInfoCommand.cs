namespace MES.Domain.Commands.Workflow.WorkflowTempInfo
{
    public class EditWorkflowTempInfoCommand : WorkflowTempInfoCommand
    {
        public EditWorkflowTempInfoCommand()
        {
                
        }

        public EditWorkflowTempInfoCommand(long id, string dataRowId, long workflowProcessTemplateId, long workflowInfoId)
        {
            Id = id;
            DataRowId = dataRowId;
            WorkflowInfoId = workflowInfoId;
            WorkflowProcessTemplateId = workflowProcessTemplateId;
        }
    }
}
