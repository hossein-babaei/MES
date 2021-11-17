using System;
using System.ComponentModel.DataAnnotations;

namespace MES.Mvc.Models
{
    public class SystemFunctionVM
    {
        public long Id { get; set; }

        [Display(Name = "SystemFunction**Name")]
        public string Name { get; set; }

        [Display(Name = "SystemFunction**Url")]
        public string Url { get; set; }

        [Display(Name = "SystemFunction**Code")]
        public string Code { get; set; }

        [Display(Name = "SystemFunction**Predecessor")]
        public int Predecessor { get; set; }

        public DateTime? HelpLastEdit { get; set; }

        public long TranslateId { get; set; }
        public string TranslateRowId { get; set; }
    }

    public class EditSystemFunctionVM
    {
        public long Id { get; set; }

        [Display(Name = "SystemFunction**Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "SystemFunction**TranslatedName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string TranslatedName { get; set; }

        [Display(Name = "SystemFunction**TranslateNavigationMap")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool TranslateNavigationMap { get; set; } = true;

        [Display(Name = "SystemFunction**TableName")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string TableName { get; set; }

        [Display(Name = "SystemFunction**TableId")]
        public long? TableId { get; set; }

        [Display(Name = "SystemFunction**Routes")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long[] Routes { get; set; }

        [Display(Name = "SystemFunction**Code")]
        [StringLength(8, MinimumLength = 4, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Code { get; set; }

        [Display(Name = "SystemFunction**Predecessor")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int Predecessor { get; set; }

        [Display(Name = "SystemFunction**SubModule")]
        public long SubModuleId { get; set; }
    }

    public class CreateSystemFunctionVM
    {
        [Display(Name = "SystemFunction**Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "SystemFunction**TranslatedName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string TranslatedName { get; set; }

        [Display(Name = "SystemFunction**TranslateNavigationMap")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool TranslateNavigationMap { get; set; } = true;

        [Display(Name = "SystemFunction**TableName")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string TableName { get; set; }

        [Display(Name = "SystemFunction**TableId")]
        public long? TableId { get; set; }

        [Display(Name = "SystemFunction**Routes")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long[] Routes { get; set; }

        [Display(Name = "SystemFunction**Code")]
        [StringLength(8, MinimumLength = 4, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Code { get; set; }

        [Display(Name = "SystemFunction**Predecessor")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int Predecessor { get; set; }

        [Display(Name = "SystemFunction**SubModule")]
        public long SubModuleId { get; set; }
    }
}
