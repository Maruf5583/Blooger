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


        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm password is required")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]
        [Compare("Password", ErrorMessage = "Password and confirmation do not match")]
        public string ConfirmPassword { get; set; }
    }
}
