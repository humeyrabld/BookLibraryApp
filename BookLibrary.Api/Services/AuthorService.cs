using BookLibrary.Api.DTOs;
using BookLibrary.Api.Interfaces;
using BookLibrary.Api.Models;

namespace BookLibrary.Api.Services;

public class AuthorService : IAuthorService
{
    private readonly IGenericRepository<Author> _authorRepository;

    public AuthorService(IGenericRepository<Author> authorRepository)
    {
        _authorRepository = authorRepository;
    }

    public async Task<IEnumerable<AuthorDto>> GetAllAsync()
    {
        var authors = await _authorRepository.GetAllAsync();

        return authors.Select(a => new AuthorDto
        {
            Id = a.Id,
            Name = a.Name
        });
    }

    public async Task<AuthorDto?> GetByIdAsync(int id)
    {
        var author = await _authorRepository.GetByIdAsync(id);

        if (author == null)
            return null;

        return new AuthorDto
        {
            Id = author.Id,
            Name = author.Name
        };
    }

    public async Task<AuthorDto> CreateAsync(CreateAuthorDto dto)
    {
        var author = new Author
        {
            Name = dto.Name
        };

        await _authorRepository.AddAsync(author);
        await _authorRepository.SaveAsync();

        return new AuthorDto
        {
            Id = author.Id,
            Name = author.Name
        };
    }

    public async Task<bool> UpdateAsync(int id, CreateAuthorDto dto)
    {
        var author = await _authorRepository.GetByIdAsync(id);

        if (author == null)
            return false;

        author.Name = dto.Name;

        _authorRepository.Update(author);
        await _authorRepository.SaveAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var author = await _authorRepository.GetByIdAsync(id);

        if (author == null)
            return false;

        _authorRepository.Delete(author);
        await _authorRepository.SaveAsync();

        return true;
    }
}
