
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Blogger.Models
{
    public class AplicationRole : IdentityRole
    {

        public string Description { get; set; }
    }
}
