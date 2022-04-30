using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Interfaces.WorkflowProcess;
using MES.Domain.Models.WorkflowProcess;
using MES.Infra.Data.Base;
using System.Collections.Generic;

namespace MES.Infra.Data.Repository.WorkflowProcess
{
    public class WorkflowProcessTemplateRepository : Repository<WorkflowProcessTemplate>, IWorkflowProcessTemplateRepository
    {
        public WorkflowProcessTemplateRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        private List<PresentationNotifierModel> Validation(CommandType commandType, WorkflowProcessTemplate WorkflowProcessTemplate)
        {
           return new List<PresentationNotifierModel>();
        }
    }
}
