using System.ComponentModel.DataAnnotations;

namespace Blogger.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage ="Email is requird")]
        [EmailAddress]
        public string Email { get; set; }

        [Required (ErrorMessage ="Password is requird ")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name ="Remember me?")]
        public bool RememberMe { get; set; }

        public string ReturnUrl { get; set; }

    }
}
