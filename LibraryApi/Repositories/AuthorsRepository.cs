using LibraryApi.Data;
using LibraryApi.Interfaces;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Repositories
{
    public class AuthorsRepository : IAuthorsRepository
    {
        private readonly LibraryContext _db;

        public AuthorsRepository(LibraryContext db)
        {
            _db = db;
        }
        

        public async Task<Author?> GetByIdAsync(int id)
        {
            return await _db.Authors.FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task AddAsync(Author author)
        {
            _db.Authors.Add(author);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Author author)
        {
            _db.Authors.Update(author);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Author author)
        {
            _db.Authors.Remove(author);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Author>> GetAllAsync()
        {
            return await _db.Authors.ToListAsync();
        }

        public async Task<List<object>> GetAuthorBookCountAsync()
        {
            return await _db.Authors.Select(a => new
            {
                a.Id,
                a.Name,
                a.DateOfBirth,
                BooksCount = a.Books.Count()
            })
            .ToListAsync<object>();
        }

        public async Task<List<Author>> SearchByNameAsync(string query)
        {
            return await _db.Authors.Where(a => a.Name.Contains(query)).ToListAsync();
        }
    }
}