using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.System
{
    public class SystemFunctionViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string TableName { get; set; }
        public long? TableId { get; set; }
        public string Code { get; set; }
        public int Predecessor { get; set; } = 0;
        public DateTime CreateDate { get; set; } = DateTime.Now;
        public DateTime? LastModifiedDate { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string CreatorId { get; set; }
        public long SubModuleId { get; set; }
        public string RowId { get; set; }
    }

    public class SystemFunctionWithNavigationPropertiesViewModel
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string TableName { get; set; }
        public long? TableId { get; set; }
        public string Code { get; set; }
        public int Predecessor { get; set; } = 0;
        public DateTime CreateDate { get; set; } = DateTime.Now;
        public DateTime? LastModifiedDate { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string CreatorId { get; set; }
        public long SubModuleId { get; set; }
        public SystemSubModuleViewModel SubModule { get; set; }
        public List<SystemFunctionModelWithNavigationPropertiesViewModel> FunctionModels { get; set; }
        public string RowId { get; set; }
    }

    public class SystemFunctionWithTranslateViewModel
    {
        public long Id { get; set; }

        [Display(Name = "SystemFunctionWithTranslateViewModel**Name")]
        public string Name { get; set; }

        [Display(Name = "SystemFunctionWithTranslateViewModel**Url")]
        public string Url { get; set; }

        [Display(Name = "SystemFunctionWithTranslateViewModel**Code")]
        public string Code { get; set; }

        [Display(Name = "SystemFunctionWithTranslateViewModel**Predecessor")]
        public int Predecessor { get; set; }

        public DateTime? HelpLastEdit { get; set; }

        public long TranslateId { get; set; }
        public string TranslateRowId { get; set; }
    }

    public class EditSystemFunctionViewModel
    {
        public long Id { get; set; }

        [Display(Name = "EditSystemFunctionViewModel**Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "EditSystemFunctionViewModel**TranslatedName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string TranslatedName { get; set; }

        [Display(Name = "EditSystemFunctionViewModel**TranslateNavigationMap")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool TranslateNavigationMap { get; set; } = true;

        [Display(Name = "EditSystemFunctionViewModel**TableName")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string TableName { get; set; }

        [Display(Name = "EditSystemFunctionViewModel**TableId")]
        public long? TableId { get; set; }

        [Display(Name = "EditSystemFunctionViewModel**Routes")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long[] Routes { get; set; }

        [Display(Name = "EditSystemFunctionViewModel**Code")]
        [StringLength(8, MinimumLength = 4, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Code { get; set; }

        [Display(Name = "EditSystemFunctionViewModel**Predecessor")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int Predecessor { get; set; }

        [Display(Name = "EditSystemFunctionViewModel**SubModule")]
        public long SubModuleId { get; set; }
    }

    public class CreateSystemFunctionViewModel
    {
        [Display(Name = "CreateSystemFunctionViewModel**Name")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "CreateSystemFunctionViewModel**TranslatedName")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string TranslatedName { get; set; }

        [Display(Name = "CreateSystemFunctionViewModel**TranslateNavigationMap")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public bool TranslateNavigationMap { get; set; } = true;

        [Display(Name = "CreateSystemFunctionViewModel**TableName")]
        [StringLength(64, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string TableName { get; set; }

        [Display(Name = "CreateSystemFunctionViewModel**TableId")]
        public long? TableId { get; set; }

        [Display(Name = "CreateSystemFunctionViewModel**Routes")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public long[] Routes { get; set; }

        [Display(Name = "CreateSystemFunctionViewModel**Code")]
        [StringLength(8, MinimumLength = 4, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Code { get; set; }

        [Display(Name = "CreateSystemFunctionViewModel**Predecessor")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        public int Predecessor { get; set; }

        [Display(Name = "CreateSystemFunctionViewModel**SubModule")]
        public long SubModuleId { get; set; }
    }

    public class RedirectByCodeViewModel
    {
        public string QueryString { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
    }

    public class FunctionJsonForNavigationMapViewModel
    {
        public long Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
    }

    public class FunctionIdTitlePairViewModel
    {
        public long Id { get; set; }
        public string Title { get; set; }
    }

    public class SupporterFunctionTreeViewModel
    {
        public long Id { get; set; }
        public string RowId { get; set; }
        public string Code { get; set; }
        public string Title { get; set; }
        public string TranslatedTitle { get; set; }
        public long ParentId { get; set; }

        public bool IsChecked { get; set; }
        public bool IsVisible { get; set; }
        public bool IsExpanded { get; set; }
        public int LevelNo { get; set; }
        public bool HasChild { get; set; }
        public int ChildCount { get; set; }
        public string TreeId { get; set; }
    }
}
