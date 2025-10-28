using LibraryApi.Models;

namespace LibraryApi.Interfaces
{
    public interface IAuthorsRepository
    {
        Task<List<Author>> GetAllAsync();
        Task<Author?> GetByIdAsync(int id);
        Task AddAsync(Author author);
        Task UpdateAsync(Author author);
        Task DeleteAsync (Author author);
        Task<List<object>> GetAuthorBookCountAsync();
        Task<List<Author>> SearchByNameAsync(string query); 
    }
}