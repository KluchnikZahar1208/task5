using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Models.DTO
{
    public class BookDto
    {
        [Required(ErrorMessage = "Title field is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "Title must be between 1 and 100 characters")]
        public string Title { get; set; }
        [Required(ErrorMessage = "Published year field is required")]
        public int PublishedYear { get; set; }
        [Required(ErrorMessage = "Author id field is required")]
        public int AuthorId { get; set; }
    }
}
