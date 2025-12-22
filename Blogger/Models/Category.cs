using Blogger.Enum;
using System.ComponentModel.DataAnnotations;

namespace Blogger.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Category name is required.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Category name must be between 2 and 100 characters.")]
        public string CategoryName { get; set; }

        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Slug is required")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Slug must be between 3 and 100 characters.")]
       
        public string Slug { get; set; }

        // Category Featured Image (Media)
        public string FeaturedImage { get; set; }

        public Status Status { get; set; }



        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        // navigation property

        public virtual ICollection<Post> Posts { get; set; } = new List<Post>();
    }
}
