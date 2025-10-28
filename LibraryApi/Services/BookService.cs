using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.Interfaces;
using LibraryApi.Models;
using LibraryApi.Models.DTO;

namespace LibraryApi.Services
{
    public class BookService : IBooksService
    {
        private readonly IBooksRepository _bookRepository;

        private readonly IAuthorsRepository _authorRepository;

        public BookService(IBooksRepository bookRepository, IAuthorsRepository authorRepository)
        {
            _bookRepository = bookRepository;
            _authorRepository = authorRepository;
        }
        public async Task<BookDto> AddAsync(BookDto dto)
        {
            var authorExists = await _authorRepository.GetByIdAsync(dto.AuthorId);
            if (authorExists is null)
            {
                throw new ArgumentException($"Author with id {dto.AuthorId} does not exist");
            }
            if (dto.PublishedYear > DateTime.UtcNow.Year || dto.PublishedYear <= 0)
            {
                throw new ArgumentException("The date of publish cannot be in the future or less than zero.");
            }

            var book = new Book()
            {
                Title = dto.Title,
                PublishedYear = dto.PublishedYear,
                AuthorId = dto.AuthorId,
            };

            await _bookRepository.AddAsync(book);
            return dto;
            
        }

        public async Task DeleteAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id)
               ?? throw new KeyNotFoundException($"Book with id {id} does not exist");
                
            await _bookRepository.DeleteAsync(book);
        }

        public async Task<List<BookDto>> GetAllAsync()
        {
            var result = await _bookRepository.GetAllAsync();
            return result.Select(b => new BookDto
            {
                Title = b.Title,
                PublishedYear = b.PublishedYear,
                AuthorId = b.AuthorId
            }).ToList();
        }

        public async Task<List<BookDto>> GetBooksAfterAsync(int year)
        {
            
            if(year <= 0 || year > DateTime.Now.Year)
            {
                throw new ArgumentException("Invalid year value");
            }
            var books = await _bookRepository.GetBooksAfter(year);
            return books.Select(b => new BookDto
            {
                Title = b.Title,
                PublishedYear = b.PublishedYear,
                AuthorId = b.AuthorId
            }).ToList();
        }

        public async Task<BookDto?> GetByIdAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id) ?? throw new KeyNotFoundException($"Book with id = {id} not found.");;

            return new BookDto()
            {
                Title = book.Title,
                PublishedYear = book.PublishedYear,
                AuthorId = book.AuthorId
            };
        }

        public async Task UpdateAsync(int id, BookDto dto)
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book is null)
            {
                throw new KeyNotFoundException($"Book with id {id} does not exist");
            }
            
            var authorExists = await _authorRepository.GetByIdAsync(dto.AuthorId);
            if (authorExists is null)
            {
                throw new ArgumentException($"Author with id {dto.AuthorId} does not exist");
            }
            if (dto.PublishedYear > DateTime.UtcNow.Year || dto.PublishedYear <= 0)
            {
                throw new ArgumentException("The date of publish cannot be in the future or less than zero.");
            }

            book.Title = dto.Title;
            book.PublishedYear = dto.PublishedYear;
            book.AuthorId = dto.AuthorId;

            await _bookRepository.UpdateAsync(book);
        }
    }
}