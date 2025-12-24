using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Blogger.Models;

namespace Blogger.Data
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        
        public DbSet<Post> Posts { get; set; }
        public DbSet<Category> Categories { get; set; }  
        public DbSet<Users> users { get; set; }         
        public DbSet<AplicationRole> Aplications { get; set; }

       

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

           
        //    modelBuilder.Entity<Category>().ToTable("Categories");

            
        //    modelBuilder.Entity<Post>().ToTable("Posts");

          
        //}
    }
}