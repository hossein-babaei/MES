using MES.Application.Library.Enums;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Mvc.Models
{
    [JsonObject(MemberSerialization.OptIn)]
    public class SheetModel
    {
        [JsonProperty]
        public int R { get; set; }
        [JsonProperty]
        public int C { get; set; }
        [JsonProperty]
        public SheetCellValueModel V { get; set; }

    }

    [JsonObject(MemberSerialization.OptIn)]
    public class SheetCellValueModel
    {
        [JsonProperty]
        public string M { get; set; }
        [JsonProperty]
        public string V { get; set; }
        [JsonProperty]
        public SheetCellFormatModel Ct { get; set; }
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class SheetCellFormatModel
    {
        [JsonProperty]
        public string Fa { get; set; }
        [JsonProperty]
        public string T { get; set; }
    }

    public class InlineEditVM
    {
        public string RowId { get; set; }
        public string Column { get; set; }
        public string Value { get; set; }
        public string CacheId { get; set; }
    }

    public class EnumNameValuePairVM
    {
        public string Name { get; set; }
        public int Value { get; set; }
    }

    public class SystemSearchModel
    {
        public string ActionMethod { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public List<SystemSearchFormModel> FormItems { get; set; }
    }

    public class SystemSearchFormModel
    {
        public string FieldLabel { get; set; }
        public string DefaultValue { get; set; } //comma seperated for select
        public string InputId { get; set; }
        public string InputName { get; set; }
        public bool IsRequired { get; set; } = true;
        public bool? IsChecked { get; set; }
        public string AdditionalInputClass { get; set; }
        public string InputContainerClass { get; set; } = "form-group col-12";
        public StandardSearchFormInputType InputType { get; set; }
    }

    public class CreateGroupChatVM
    {
        [Display(Name = "CreateGroupChatVM**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "CreateGroupChatVM**Avatar")]
        public IFormFile Avatar { get; set; }

        [Display(Name = "CreateGroupChatVM**Users")]
        public string SelectedUsers { get; set; }
    }

    public class EditGroupChatVM
    {
        public string RowId { get; set; }

        [Display(Name = "EditGroupChatVM**Title")]
        [Required(ErrorMessage = "Filling {0} is required.")]
        [StringLength(128, MinimumLength = 2, ErrorMessage = "{0} must be between {2} and {1} characters.")]
        public string Title { get; set; }

        [Display(Name = "EditGroupChatVM**Avatar")]
        public IFormFile Avatar { get; set; }
    }
}
