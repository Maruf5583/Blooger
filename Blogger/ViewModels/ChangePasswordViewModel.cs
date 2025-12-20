using System.ComponentModel.DataAnnotations;

namespace Blogger.ViewModels
{
    public class ChangePasswordViewModel
    {



        [Required(ErrorMessage = "Email is reqird")]
        [EmailAddress]
        public string Email { get; set; }


        [Required(ErrorMessage = "password is requird ")]
        [StringLength(40, MinimumLength = 8, ErrorMessage = "the {0} Must be at {2} and one ")]
        [DataType(DataType.Password)]
        [Display (Name ="New Password")]
        [Compare("ConfirmNewPassword", ErrorMessage = "Password does not Match")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "confirm pasword is reqird")]
        [DataType(DataType.Password)]
        [Display(Name ="Confirm New Password")]
        public string ConfirmNewPassword { get; set; }
    }
}
