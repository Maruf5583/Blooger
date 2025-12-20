using System.ComponentModel.DataAnnotations;

namespace Blogger.ViewModels.Role
{
    public class RoleviewM0del
    {
        public string RoleId { get; set; }

        [Required(ErrorMessage ="Role name is requird")]
        [Display(Name ="Role name")]
        public string RoleName { get; set; }

       public string Description { get; set; }

        public List <string> Users { get; set; }

    }
}
