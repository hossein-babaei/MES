using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.StoredProcedure
{
    public class StoredProcedureDetailViewModel
    {
        [Display(Name = "StoredProcedureDetailViewModel**ParameterName")]
        public string ParameterName { get; set; }

        [Display(Name = "StoredProcedureDetailViewModel**ParameterType")]
        public string ParameterType { get; set; }
    }
}
