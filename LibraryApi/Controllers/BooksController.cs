using LibraryApi.Data;
using LibraryApi.Models;
using LibraryApi.Models.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers
{
    [Route("api/books")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly LibraryContext _context;
        public BooksController(LibraryContext libraryContext)
        {
            _context = libraryContext;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<Book>>> GetAllAsync()
        {
            try
            {
                var books = await _context.Books
                .Select(b => new
                {
                    b.Id,
                    b.Title,
                    b.PublishedYear
                })
                .ToListAsync();

                return books.Any() ? Ok(books) : NotFound("No books data");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error in database:{ex}");
            }
            
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BookDto>> AddAsync([FromBody] BookDto bookDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var author = await _context.Authors.FirstOrDefaultAsync(a => a.Id == bookDto.AuthorId);

                if (author is null)
                {
                    return BadRequest($"Author with id = {bookDto.AuthorId} does not exist");
                }

                if (bookDto.PublishedYear > DateTime.UtcNow.Year || bookDto.PublishedYear <= 0)
                {
                    return BadRequest("The date of publish cannot be in the future or less than zero.");
                }

                var book = new Book()
                {
                    Title = bookDto.Title,
                    PublishedYear = bookDto.PublishedYear,
                    AuthorId = author.Id,
                };

                _context.Books.Add(book);
                await _context.SaveChangesAsync();

                return StatusCode(StatusCodes.Status201Created, bookDto);
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(StatusCodes.Status409Conflict, $"Database conflict: {ex}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Unexpected error: {ex}");
            }

            
        }

        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<BookDto>> GetByIdAsync(int id)
        {
            try
            {
                var book = await _context.Books
                    .FirstOrDefaultAsync(b => b.Id == id);

                if (book == null)
                {
                    return NotFound();
                }

                return Ok(
                    new BookDto()
                    {
                        Title = book.Title,
                        PublishedYear = book.PublishedYear,
                        AuthorId = book.AuthorId
                    }
                );
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving data: {ex}");
            }
            
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            try
            {
                var book = await _context.Books
                    .FirstOrDefaultAsync(b => b.Id == id);

                if (book is null)
                {
                    return NotFound($"Book with id = {id} does not exist");
                }

                _context.Books.Remove(book);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(StatusCodes.Status409Conflict, $"Database conflict{ex}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Unexpected error: {ex}");
            }
        }

        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> UpdateAsync(int id, [FromBody]BookDto bookDto)
        {
            if (!ModelState.IsValid || bookDto is null)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var book = await _context.Books
                    .FirstOrDefaultAsync(b => b.Id == id);

                if (book is null)
                {
                    return NotFound($"Book with id = {id} does not exist");
                }

                var author = await _context.Books
                    .FirstOrDefaultAsync(a => a.Id == bookDto.AuthorId);

                if (author is null)
                {
                    return NotFound($"Author with id = {bookDto.AuthorId} does not exist");
                }

                if (bookDto.PublishedYear > DateTime.UtcNow.Year || bookDto.PublishedYear <= 0)
                {
                    return BadRequest("The date of publish cannot be in the future or less than zero.");
                }

                book.Title = bookDto.Title;
                book.PublishedYear = bookDto.PublishedYear;
                book.AuthorId = bookDto.AuthorId;

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (DbUpdateException ex)
            {
                return StatusCode(StatusCodes.Status409Conflict, $"Database conflict: {ex}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Unexpected error: {ex}");
            }
        }

        [HttpGet("after/{year}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<BookDto>>> GetBooksAfter(int year)
        {
            if(year <= 0 || year > DateTime.Now.Year)
            {
                return BadRequest("Wrong year value");
            }

            try
            {
                var books = await _context.Books
                    .Where(b => b.PublishedYear > year)
                    .Select(b => new BookDto
                        {
                            Title = b.Title,
                            PublishedYear = b.PublishedYear,
                        })
                    .ToListAsync();

                if (books.Any())
                {
                    return Ok(books);
                }

                return NotFound($"There are no books published after {year}");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error in database:{ex}");
            }
        }
    }
}