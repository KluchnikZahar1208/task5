using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Title field is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 100 characters")]
        public string Title { get; set; } = string.Empty;
        [Required(ErrorMessage = "Published year field is required")]
        public int PublishedYear { get; set; }
        [Required(ErrorMessage = "Author id field is required")]
        public int AuthorId { get; set; }
        public Author? Author { get; set; }
    }
}
