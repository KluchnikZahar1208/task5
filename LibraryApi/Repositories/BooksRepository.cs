using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.Data;
using LibraryApi.Interfaces;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Repositories
{
    public class BooksRepository : IBooksRepository
    {
        private readonly LibraryContext _db;

        public BooksRepository(LibraryContext db)
        {
            _db = db;
        }
        public async Task AddAsync(Book book)
        {
            await _db.Books.AddAsync(book);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Book book)
        {
            _db.Books.Remove(book);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Book>> GetAllAsync()
        {
            return await _db.Books.ToListAsync();
        }

        public async Task<List<Book>> GetBooksAfter(int year)
        {
            return await _db.Books.Where(b => b.PublishedYear > year).ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _db.Books.FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task UpdateAsync(Book book)
        {
            _db.Books.Update(book);
            await _db.SaveChangesAsync();
        }
    }
}