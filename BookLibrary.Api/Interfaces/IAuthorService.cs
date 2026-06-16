using BookLibrary.Api.DTOs;

namespace BookLibrary.Api.Interfaces;

public interface IAuthorService
{
    Task<IEnumerable<AuthorDto>> GetAllAsync();
    Task<AuthorDto?> GetByIdAsync(int id);
    Task<AuthorDto> CreateAsync(CreateAuthorDto dto);
    Task<bool> UpdateAsync(int id, CreateAuthorDto dto);
    Task<bool> DeleteAsync(int id);
}
