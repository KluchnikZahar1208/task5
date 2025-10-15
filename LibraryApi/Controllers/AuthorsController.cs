using LibraryApi.Data;
using LibraryApi.Models;
using LibraryApi.Models.DTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Controllers
{
    [Route("api/authors")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly LibraryContext _context;

        public AuthorsController(LibraryContext context)
        {
            _context = context;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<Author>>> GetAllAsync()
        {
            try
            {
                var authors = await _context.Authors
                .Select(a => new
                {
                    a.Id,
                    a.Name,
                    a.DateOfBirth
                })
                .ToListAsync();

                return authors.Any() ? Ok(authors) : NotFound("No authors data");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error in database:{ex}");
            }

        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<AuthorDto>> AddAsync([FromBody] AuthorDto authorDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                if(authorDto.DateOfBirth.Date > DateTime.UtcNow.Date)
                {
                    return BadRequest("The date of birth cannot be in the future.");
                }

                var author = new Author
                {
                    Name = authorDto.Name,
                    DateOfBirth = authorDto.DateOfBirth
                };

                _context.Authors.Add(author);
                await _context.SaveChangesAsync();

                return StatusCode(StatusCodes.Status201Created, authorDto);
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
        public async Task<ActionResult<AuthorDto>> GetByIdAsync(int id)
        {
            try
            {
                var author = await _context.Authors
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (author is null)
                {
                    return NotFound();
                }

                return Ok(
                    new AuthorDto()
                    {
                        Name = author.Name,
                        DateOfBirth = author.DateOfBirth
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
                var author = _context.Authors.FirstOrDefault(a => a.Id == id);

                if (author is null)
                {
                    return NotFound($"Author with id = {id} does not exist");
                }

                _context.Authors.Remove(author);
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
        public async Task<ActionResult> UpdateAsync(int id, [FromBody] AuthorDto authorDto)
        {
            if (!ModelState.IsValid || authorDto is null)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var author = await _context.Authors.FirstOrDefaultAsync(a => a.Id == id);

                if (author is null)
                {
                    return NotFound($"Author with id = {id} does not exist");
                }

                if (authorDto.DateOfBirth.Date > DateTime.UtcNow.Date)
                {
                    return BadRequest("The date of birth cannot be in the future.");
                }

                author.Name = authorDto.Name;
                author.DateOfBirth = authorDto.DateOfBirth;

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

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("booksCount")]
        public async Task<ActionResult<List<Author>>> GetAuthorBookCount()
        {
            try
            {
                var result = await _context.Authors
                    .Select(a => new
                    {
                        a.Id,
                        a.Name,
                        a.DateOfBirth,
                        BooksCount = a.Books.Count()
                    })
                    .ToListAsync();

                return Ok(result);
            }
            catch(Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error in calculating books: {ex}");
            }
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        [HttpGet("search")]
        public async Task<ActionResult<List<AuthorDto>>> SearchByName(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return BadRequest("'Query' can not be empty");
            }

            try
            {
                var authors = await _context.Authors
                    .Where(a => a.Name.Contains(query))
                    .Select(a => new AuthorDto
                    {
                        Name = a.Name,
                        DateOfBirth = a.DateOfBirth
                    })
                    .ToListAsync();

                if (authors.Any())
                {
                    return Ok(authors);
                }
                return NotFound($"No authors containing '{query}' were found.");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error in searching authors: {ex}");
            }
        }
    }
}
