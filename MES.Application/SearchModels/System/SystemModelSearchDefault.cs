using System.ComponentModel.DataAnnotations.Schema;

namespace MES.Application.SearchModels
{
    public class SystemModelSearchDefaultSearchModel
    {
        public long Id { get; set; }
        public string PropertyName { get; set; }

        [ForeignKey(nameof(SystemModel))]
        public long SystemModelId { get; set; }
        public SystemModelSearchModel SystemModel { get; set; }

        [ForeignKey(nameof(ApplicationUser))]
        public string UserId { get; set; }
        public ApplicationUserSearchModel ApplicationUser { get; set; }
    }
}
