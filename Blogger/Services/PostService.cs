using Blogger.Data;
using Blogger.Enum;
using Blogger.Models;
using Microsoft.EntityFrameworkCore;

namespace Blogger.Services
{
    public class PostService
    {
        private readonly AppDbContext _dbContext;
      

        //public static List<Post> Posts { get; set; } = new List<Post>
        //{
        //    new Post
        //    {
        //        Title = "Introduction to ASP.NET Core",
        //        Slug = "introduction-to-aspnet-core",
        //        Content = "ASP.NET Core is a powerful, open-source web framework...",
        //        Status = Status.Published
        //    },
        //    new Post
        //    {
        //        Title = "Understanding Dependency Injection",
        //        Slug = "understanding-dependency-injection",
        //        Content = "Dependency Injection (DI) helps your application...",
        //        Status = Status.Draft
        //    },
        //    new Post
        //    {
        //        Title = "What Is Model Binding in MVC?",
        //        Slug = "what-is-model-binding-in-mvc",
        //        Content = "Model Binding automatically maps data...",
        //        Status = Status.Published
        //    },
        //    new Post
        //    {
        //        Title = "Routing in ASP.NET Core Explained",
        //        Slug = "routing-in-aspnet-core-explained",
        //        Content = "Routing decides how URLs map...",
        //        Status = Status.Published
        //    },
        //    new Post
        //    {
        //        Title = "How to Work With Middleware",
        //        Slug = "how-to-work-with-middleware",
        //        Content = "Middleware processes requests and responses...",
        //        Status = Status.Published
        //    }
        //};

        public PostService (AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

      
        public  List<Post> GetAllPost()
        {
           
            return _dbContext.Posts.ToList();

            }

        public void AddPost (Post post)
        {
            if (post != null)
                _dbContext.Posts.Add(post);
        }
    }
}
