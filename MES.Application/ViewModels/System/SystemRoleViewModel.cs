using System.ComponentModel.DataAnnotations;

namespace MES.Application.ViewModels.System
{
    public class SystemRoleViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
    }

    public class RoleManagementViewModel
    {
        public string Id { get; set; }

        [Display(Name = "RoleManagementViewModel**Name")]
        public string Name { get; set; }

        [Display(Name = "RoleManagementViewModel**Selected")]
        public bool Selected { get; set; }
    }

    public class UsersInRoleViewModel
    {
        public string Id { get; set; }
        public string Fullname { get; set; }
    }

}
