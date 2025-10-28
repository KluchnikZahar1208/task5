using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.Models.DTO;

namespace LibraryApi.Interfaces
{
    public interface IBooksService
    {
         Task<List<BookDto>> GetAllAsync();
        Task<BookDto?> GetByIdAsync(int id);
        Task<BookDto> AddAsync(BookDto dto);
        Task UpdateAsync(int id, BookDto dto);
        Task DeleteAsync(int id);
        Task<List<BookDto>> GetBooksAfterAsync(int year);
    }
}