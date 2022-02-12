using System.Collections.Generic;

namespace MES.Application.SearchModels.Workflow
{
    public class WorkflowMessageCategorySearchModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string UserId { get; set; }
        public ApplicationUserSearchModel ApplicationUser { get; set; }

        public ICollection<WorkflowRecipientSearchModel> WorkflowRecipients_CategoryId { get; set; }
    }
}
