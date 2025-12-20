using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Blogger.ViewModels
{
    public class RegisterViewModel
    {
        [Required (ErrorMessage ="Name is required ")]

        public string Name { get; set; }

        [Required(ErrorMessage ="Email is reqird")]
        [EmailAddress]
        [Remote(action: "IsEmailAddressExists", controller: "Account")]

        public string Email { get; set; }


        [Required(ErrorMessage ="password is requird ")]
        [StringLength(40,MinimumLength =8, ErrorMessage="the {0} Must be at {2} and one ")]
        [DataType(DataType.Password)]
        [Compare("ConfirmPassword",ErrorMessage ="Password does not Match")]
        public string Password { get; set; }

        [Required (ErrorMessage ="confirm pasword is reqird")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
    }
}
