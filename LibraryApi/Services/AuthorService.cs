using LibraryApi.Interfaces;
using LibraryApi.Models;
using LibraryApi.Models.DTO;

namespace LibraryApi.Services
{
    public class AuthorService : IAuthorsService
    {
        private readonly IAuthorsRepository _repository;
        public AuthorService(IAuthorsRepository repository)
        {
            _repository = repository;
        }
        public async Task<AuthorDto> AddAsync(AuthorDto dto)
        {
            if (dto.DateOfBirth > DateTime.UtcNow.Date)
            {
                throw new ArgumentException("The date of birth cannot be in the future.");
            }

            var author = new Author
            {
                Name = dto.Name,
                DateOfBirth = dto.DateOfBirth
            };

            await _repository.AddAsync(author);

            return dto;
        }

        public async Task DeleteAsync(int id)
        {
            var author = await _repository.GetByIdAsync(id) 
                ?? throw new KeyNotFoundException($"Author with id = {id} not found.");

            await _repository.DeleteAsync(author);

        }

        public async Task<List<AuthorDto>> GetAllAsync()
        {
            var authors = await _repository.GetAllAsync();

            if (!authors.Any())
            {
                throw new KeyNotFoundException("No authors found.");
            }

            return authors.Select(a => new AuthorDto
            {
                Name = a.Name,
                DateOfBirth = a.DateOfBirth
            }).ToList();
        }

        public async Task<List<object>> GetAuthorBookCountAsync()
        {
            var result = await _repository.GetAuthorBookCountAsync();
            return result;
        }

        public async Task<AuthorDto?> GetByIdAsync(int id)
        {
            var author = await _repository.GetByIdAsync(id) 
                ?? throw new KeyNotFoundException($"Author with id = {id} not found.");

            return new AuthorDto
            {
                Name = author.Name,
                DateOfBirth = author.DateOfBirth
            };
        }

        public async Task<List<AuthorDto>> SearchByNameAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                throw new ArgumentException("Query cannot be empty.");

            var authors = await _repository.SearchByNameAsync(query);

            if (!authors.Any())
                throw new KeyNotFoundException($"No authors containing '{query}' were found.");

            return authors.Select(a => new AuthorDto
            {
                Name = a.Name,
                DateOfBirth = a.DateOfBirth
            }).ToList();
        }

        public async Task UpdateAsync(int id, AuthorDto dto)
        {
            var author = await _repository.GetByIdAsync(id)
                ?? throw new KeyNotFoundException($"Author with id = {id} not found.");

            author.Name = dto.Name;
            author.DateOfBirth = dto.DateOfBirth;
            await _repository.UpdateAsync(author);
        }
    }
}