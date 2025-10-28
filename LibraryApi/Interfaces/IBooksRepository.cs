using LibraryApi.Models;

namespace LibraryApi.Interfaces
{
    public interface IBooksRepository
    {
        Task<List<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
        Task AddAsync(Book book);
        Task UpdateAsync(Book book);
        Task DeleteAsync(Book book);
        Task<List<Book>> GetBooksAfter(int year);
    }
}