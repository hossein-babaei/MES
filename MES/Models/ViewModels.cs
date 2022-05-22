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
#pragma warning disable IDE1006 // Naming Styles
        public string name { get; set; }
#pragma warning restore IDE1006 // Naming Styles

        [JsonProperty]
#pragma warning disable IDE1006 // Naming Styles
        public int index { get; set; }
#pragma warning restore IDE1006 // Naming Styles

        [JsonProperty]
#pragma warning disable IDE1006 // Naming Styles
        public int order { get; set; }
#pragma warning restore IDE1006 // Naming Styles

        [JsonProperty]
#pragma warning disable IDE1006 // Naming Styles
        public int status { get; set; }
#pragma warning restore IDE1006 // Naming Styles

        [JsonProperty]
#pragma warning disable IDE1006 // Naming Styles
        public List<SheetCellDataModel> celldata { get; set; }
#pragma warning restore IDE1006 // Naming Styles

    }

    [JsonObject(MemberSerialization.OptIn)]
    public class SheetCellDataModel
    {
        [JsonProperty]
#pragma warning disable IDE1006 // Naming Styles
        public int r { get; set; }
#pragma warning restore IDE1006 // Naming Styles
        [JsonProperty]
#pragma warning disable IDE1006 // Naming Styles
        public int c { get; set; }
#pragma warning restore IDE1006 // Naming Styles
        [JsonProperty]
#pragma warning disable IDE1006 // Naming Styles
        public SheetCellValueModel v { get; set; }
#pragma warning restore IDE1006 // Naming Styles

    }

    [JsonObject(MemberSerialization.OptIn)]
    public class SheetCellValueModel
    {
        [JsonProperty]
#pragma warning disable IDE1006 // Naming Styles
        public string m { get; set; }
#pragma warning restore IDE1006 // Naming Styles
        [JsonProperty]
#pragma warning disable IDE1006 // Naming Styles
        public string v { get; set; }
#pragma warning restore IDE1006 // Naming Styles
        [JsonProperty]
#pragma warning disable IDE1006 // Naming Styles
        public SheetCellFormatModel ct { get; set; }
#pragma warning restore IDE1006 // Naming Styles
    }

    [JsonObject(MemberSerialization.OptIn)]
    public class SheetCellFormatModel
    {
        [JsonProperty]
#pragma warning disable IDE1006 // Naming Styles
        public string fa { get; set; }
#pragma warning restore IDE1006 // Naming Styles
        [JsonProperty]
#pragma warning disable IDE1006 // Naming Styles
        public string t { get; set; }
#pragma warning restore IDE1006 // Naming Styles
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
