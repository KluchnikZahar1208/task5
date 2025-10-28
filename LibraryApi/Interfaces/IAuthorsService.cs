using LibraryApi.Models.DTO;

namespace LibraryApi.Interfaces
{
    public interface IAuthorsService
    {
        Task<List<AuthorDto>> GetAllAsync();
        Task<AuthorDto?> GetByIdAsync(int id);
        Task<AuthorDto> AddAsync(AuthorDto dto);
        Task UpdateAsync(int id, AuthorDto dto);
        Task DeleteAsync(int id);
        Task<List<object>> GetAuthorBookCountAsync();
        Task<List<AuthorDto>> SearchByNameAsync(string query);
    }
}