using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Blogger.Models
{
    public class Users : IdentityUser

    {
        public string FullName { get; set; }


    }

}
