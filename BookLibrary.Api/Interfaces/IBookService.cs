using BookLibrary.Api.DTOs;

namespace BookLibrary.Api.Interfaces;

public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAllAsync();

    Task<BookDto?> GetByIdAsync(int id);

    Task<BookDto> CreateAsync(CreateBookDto dto);

    Task<bool> UpdateAsync(int id, CreateBookDto dto);

    Task<bool> DeleteAsync(int id);
}
