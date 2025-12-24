using Blogger.Data;
using Blogger.Enum;
using Blogger.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System.IO;

namespace Blogger.Controllers


{
    [Authorize]
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public CategoryController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

       
        public async Task<IActionResult> List([FromQuery] string searching, Status? status)
        {
            IQueryable<Category> query = _context.Categories; 

            if (!string.IsNullOrWhiteSpace(searching))
            {
                searching = searching.ToLower();
                query = query.Where(x =>
                    x.CategoryName.ToLower().Contains(searching) ||
                    x.Description.ToLower().Contains(searching));
            }

            if (status != null)
            {
                query = query.Where(x => x.Status == status);
            }

            var categories = await query.ToListAsync();
            return View(categories); 
        }

        // GET: /Category/Create
        public IActionResult Create()
        {
            return View(); 
        }

    


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Category category, IFormFile blogImage)
        {
            if (ModelState.IsValid)
            {
                if (blogImage.Length > 0)
                {
                    string filePath = Path.Combine(_environment.WebRootPath + @"\Imgs\Category\", blogImage.FileName);

                    using (FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        await blogImage.CopyToAsync(fileStream);
                    }
                
                    category.FeaturedImage = blogImage.FileName;
                    _context.Categories.Add(category);
                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(List));
                }

                ModelState.AddModelError("", "Post data invalid.");
                return View(category);
            }

            return View(category);
        }


        public async Task<IActionResult> View(int id)
        {
            if (id <= 0) return BadRequest("Id is not given");

            var category = await _context.Categories.Include(category=>category.Posts).FirstOrDefaultAsync(x => x.Id == id);
            if (category is not null) return View(category);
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

            var catagory = await _context.Categories.FindAsync(id);

            if (catagory == null)
            {
                TempData["Error"] = "Post not found or already deleted!";
            }
            else
            {
                _context.Categories.Remove(catagory);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"\"{catagory.CategoryName}\" deleted successfully!";
            }

            return RedirectToAction(nameof(List));
        }






        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Category category, IFormFile? blogImage)
        {
            if (id != category.Id) return NotFound();

            if (ModelState.IsValid)
            {
                // Image update
                if (blogImage != null && blogImage.Length > 0)
                {
                    // Delete old image
                    if (!string.IsNullOrEmpty(category.FeaturedImage))
                    {
                        var oldPath = Path.Combine(_environment.WebRootPath, "Imgs", "Category", category.FeaturedImage);
                        if (System.IO.File.Exists(oldPath)) System.IO.File.Delete(oldPath);
                    }

                    // Upload new
                    var uploadsFolder = Path.Combine(_environment.WebRootPath, "Imgs", "Category");
                    Directory.CreateDirectory(uploadsFolder);
                    string uniqueName = Guid.NewGuid() + "_" + Path.GetFileName(blogImage.FileName);
                    string newPath = Path.Combine(uploadsFolder, uniqueName);

                    using (var stream = new FileStream(newPath, FileMode.Create))
                    {
                        await blogImage.CopyToAsync(stream);
                    }

                    category.FeaturedImage = uniqueName;
                }

                category.UpdatedAt = DateTime.Now;
                _context.Update(category);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Category updated successfully!";
                return RedirectToAction(nameof(List));
            }

            return View(category);
        }

    }
}