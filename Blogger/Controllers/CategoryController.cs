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
           
            ModelState.Remove("Slug");

            if (ModelState.IsValid)
            {
                
                if (blogImage != null && blogImage.Length > 0)
                {
                    string uploadsFolder = Path.Combine(_environment.WebRootPath, "Imgs", "Category");
                    Directory.CreateDirectory(uploadsFolder);

                    string uniqueFileName = Guid.NewGuid().ToString() + "_" + blogImage.FileName;
                    string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var fileStream = new FileStream(filePath, FileMode.Create))
                    {
                        await blogImage.CopyToAsync(fileStream);
                    }

                    category.FeaturedImage = uniqueFileName;
                }

                category.CreatedAt = DateTime.Now;
                category.UpdatedAt = DateTime.Now;
                category.IsActive = true;

                _context.Categories.Add(category);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Category created successfully!";
                return RedirectToAction(nameof(List));
            }

            
            return View(category);
        }
    }
}