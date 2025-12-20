using Blogger.Data;
using Blogger.Enum;
using Blogger.Models;
using Blogger.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Framework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;


namespace Blogger.Controllers
{
    [Authorize]
    public class PostController : Controller
    {
       

        private readonly AppDbContext _context;

        private readonly IWebHostEnvironment _environment;
        
      //  private List<Post> Posts=new List<Post>();

        public PostController (AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;

           // Posts = PostService.Posts;
        }




        public async Task <IActionResult> List([FromQuery] string searching ,Status? status)
        {

            
            var posts = _context.Posts.ToList();

           

            if (string.IsNullOrWhiteSpace(searching) && status == null) { 
            
                posts=await _context.Posts.ToListAsync();
              
                _context.SaveChanges();
            
            }
            else if (!string.IsNullOrWhiteSpace(searching)&& status == null)
            {
                posts = posts.Where(x => x.Content.ToLower().Contains(searching.ToLower()) ||
                x.Title.ToLower().Contains(searching.ToLower())).ToList() ;
            }

            else if (string.IsNullOrWhiteSpace(searching)&& status != null)
            {
                posts = posts.Where(x => x.Status == status)
               .ToList();
            }

            else
            {
                posts =posts.Where(x=>x.Content.ToLower().Contains(searching .ToLower()) || 
                x.Title.ToLower().Contains(searching.ToLower()) ||x.Status== status ).ToList();
            }
         

            
            return View(posts);
        }

        public IActionResult Create ()
        {
            

            return View();
        }

             [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Create(Post post, IFormFile blogImage)
            {
              if (ModelState.IsValid)
             {
          if (blogImage.Length > 0)
        {
            string filePath = Path.Combine(_environment.WebRootPath + @"\Imgs\Posts\", blogImage.FileName);

            using (FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                await blogImage.CopyToAsync(fileStream);
            }

            
            
            
            post.UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            post.Media = blogImage.FileName;
            _context.Posts.Add(post);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(List));
        }

        ModelState.AddModelError("", "Post data invalid.");
        return View(post);
    }

    return View(post);
}



        public async Task <IActionResult> Edit([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest("Post id is invalid");

            Post post =await _context. Posts.FirstOrDefaultAsync(x => x.Id == id);

            if (post == null)
                return NotFound("Post not found");

            return View(post);
        }



        [HttpPost]
        public async Task<IActionResult> Edit(int id, Post post, IFormFile blogImage)
        {
            if (id <= 0 || post == null)
                return BadRequest("Invalid post.");

            var existingPost = await _context.Posts.FirstOrDefaultAsync(x => x.Id == id);
            if (existingPost == null)
                return NotFound();

            string uploadFolder = Path.Combine(_environment.WebRootPath, "Imgs", "Posts");

            
            if (blogImage != null && blogImage.Length > 0)
            {
               
                if (!string.IsNullOrEmpty(existingPost.Media))
                {
                    string oldImagePath = Path.Combine(uploadFolder, existingPost.Media);

                    if (System.IO.File.Exists(oldImagePath))
                        System.IO.File.Delete(oldImagePath);
                }

                // ---- Save new image ----
                string newFileName = Guid.NewGuid().ToString() + Path.GetExtension(blogImage.FileName);
                string newFilePath = Path.Combine(uploadFolder, newFileName);

                using (var stream = new FileStream(newFilePath, FileMode.Create))
                {
                    await blogImage.CopyToAsync(stream);
                }

                existingPost.Media = newFileName;
            }

            
            existingPost.Title = post.Title;
            existingPost.Slug = post.Slug;
            existingPost.Content = post.Content;
            existingPost.Status = post.Status;

            _context.Posts.Update(existingPost);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(List));
        }






        public async Task <IActionResult> View (int id)
        {
            if (id <= 0) return BadRequest("Id is not given");

            var post = await _context.Posts.FirstOrDefaultAsync(x=>x.Id == id);
            if (post is not null) return View(post);
            return NotFound();
        }



        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
            {
                TempData["Error"] = "Invalid post ID";
                return RedirectToAction(nameof(List));
            }

            var post = await _context.Posts.FindAsync(id);

            if (post == null)
            {
                TempData["Error"] = "Post not found or already deleted!";
            }
            else
            {
                _context.Posts.Remove(post);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"\"{post.Title}\" deleted successfully!";
            }

            return RedirectToAction(nameof(List));
        }
    }
}
