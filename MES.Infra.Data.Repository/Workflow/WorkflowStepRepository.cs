using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.DirectCommands.Workflow.WorkflowStep;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;
using MES.Infra.Data.Base;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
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

        public IQueryable<WorkflowStepDiagramCommand> WorkflowStepDiagrams(string messageRowId)
        {
            var db = _dbFactory.DbContext;

            return from step in db.WorkflowStep
                   join creator in db.ApplicationUser on step.CreatorId equals creator.Id
                   join m in db.ApplicationUser on step.ModifierId equals m.Id into mm
                   from modifier in mm.DefaultIfEmpty()
                   where step.WorkflowInfoId.Equals
                   (
                       db.WorkflowMessage.Where(a => a.RowId.Equals(messageRowId)).Include(a => a.WorkflowStep).Select(a => a.WorkflowStep.WorkflowInfoId).First()
                   )
                   select new WorkflowStepDiagramCommand
                   {
                       StepSequence = step.StepSequence,
                       CreatorName = creator.Firstname + " " + creator.Lastname,
                       ModifierName = modifier == null ? string.Empty : modifier.Firstname + " " + modifier.Lastname,
                       ReturnToStepSequence = step.ReturnToStepSequence,
                       Status = step.Status,
                       StepRowId = step.RowId,
                       Title = step.Title,
                       CreateDateTime = step.CreateDateTime,
                       Id = step.Id
                   };
        }

        private List<PresentationNotifierModel> Validation(CommandType commandType, WorkflowStep workflowStep)
        {
           return new List<PresentationNotifierModel>();
        }
    }
}
