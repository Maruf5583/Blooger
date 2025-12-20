using Microsoft.EntityFrameworkCore;
using Blogger.Models;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
namespace Blogger.Data
{
    public class AppDbContext : IdentityDbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { 
        
        
         
        
        }


        public DbSet<Post> Posts { get; set; }
        public DbSet<Users> users { get; set; }
        public DbSet<AplicationRole> Aplications { get; set; }
    }
}
