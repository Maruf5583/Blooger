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

        // সঠিক নামে DbSet গুলো
        public DbSet<Post> Posts { get; set; }
        public DbSet<Category> Categories { get; set; }  
        public DbSet<Users> users { get; set; }         
        public DbSet<AplicationRole> Aplications { get; set; }

        // গুরুত্বপূর্ণ: টেবিলের নাম সঠিক রাখার জন্য
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Category টেবিলের নাম স্পষ্টভাবে "Categories" রাখা
            modelBuilder.Entity<Category>().ToTable("Categories");

            // Post টেবিলের নাম "Posts"
            modelBuilder.Entity<Post>().ToTable("Posts");

            // যদি চাও Users টেবিলের নাম কাস্টম করতে
            // modelBuilder.Entity<Users>().ToTable("Users");
        }
    }
}