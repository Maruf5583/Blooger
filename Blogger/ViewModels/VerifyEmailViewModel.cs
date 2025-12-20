using System.ComponentModel.DataAnnotations;

namespace Blogger.ViewModels
{
    public class VerifyEmailViewModel
    {


        [Required(ErrorMessage = "Email is reqird")]
        [EmailAddress]
        public string Email { get; set; }


    }
}
