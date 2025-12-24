using Blogger.Data;
using Blogger.Enum;
using Blogger.Models;
using Blogger.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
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
        
   

        public PostController (AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;

           
        }




        
        public async Task<IActionResult> List([FromQuery] string searching, Status? status)
        {
            IQueryable<Post> query = _context.Posts;

            if (!string.IsNullOrWhiteSpace(searching))
            {
                searching = searching.ToLower();
                query = query.Where(x =>
                    x.Title.ToLower().Contains(searching) ||
                    x.Content.ToLower().Contains(searching));
            }

            if (status != null)
            {
                query = query.Where(x => x.Status == status);
            }

           

            var posts = await query.ToListAsync();
            return View(posts);
        }

      
        public async Task<IActionResult> Create()
        {

            ViewBag.CategoryList = await _context.Categories
                .Where(catagory => catagory.IsActive)
                .Select(catagory => new SelectListItem
                {
                    Value = catagory.Id.ToString(),
                    Text = catagory.CategoryName
                })
                .ToListAsync();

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

            
            
            
            post.UserId = GetUserId();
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





        private string GetUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
    }



}
