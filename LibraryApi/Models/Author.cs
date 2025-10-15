using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Models
{
    public class Author
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "Name of author is required")]
        [StringLength(100,MinimumLength = 1,ErrorMessage = "The {0} must be between {2} and {1} characters long.")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Date of Birth is required")] //TODO: add check future date of birth
        public DateTime DateOfBirth { get; set; }
        public List<Book> Books { get; set; } = new ();
    }
}
