using System.ComponentModel.DataAnnotations;

namespace LibraryApi.Models.DTO
{
    public class AuthorDto
    {
        [Required(ErrorMessage = "Name of author is required")]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "The {0} must be between {2} and {1} characters long.")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Date of Birth is required")]
        public DateTime DateOfBirth { get; set; }
    }
}
