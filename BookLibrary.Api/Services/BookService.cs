using BookLibrary.Api.DTOs;
using BookLibrary.Api.Interfaces;
using BookLibrary.Api.Models;

namespace BookLibrary.Api.Services;

public class BookService : IBookService
{
    private readonly IGenericRepository<Book> _bookRepository;

    public BookService(IGenericRepository<Book> bookRepository)
    {
        _bookRepository = bookRepository;
    }

    public async Task<IEnumerable<BookDto>> GetAllAsync()
    {
        var books = await _bookRepository.GetAllAsync();

        return books.Select(b => new BookDto
        {
            Id = b.Id,
            Title = b.Title,
            Genre = b.Genre,
            PublishedYear = b.PublishedYear,
            AuthorId = b.AuthorId
        });
    }

    public async Task<BookDto?> GetByIdAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);

        if (book == null)
            return null;

        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Genre = book.Genre,
            PublishedYear = book.PublishedYear,
            AuthorId = book.AuthorId
        };
    }

    public async Task<BookDto> CreateAsync(CreateBookDto dto)
    {
        var book = new Book
        {
            Title = dto.Title,
            Genre = dto.Genre,
            PublishedYear = dto.PublishedYear,
            AuthorId = dto.AuthorId
        };

        await _bookRepository.AddAsync(book);
        await _bookRepository.SaveAsync();

        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Genre = book.Genre,
            PublishedYear = book.PublishedYear,
            AuthorId = book.AuthorId
        };
    }

    public async Task<bool> UpdateAsync(int id, CreateBookDto dto)
    {
        var book = await _bookRepository.GetByIdAsync(id);

        if (book == null)
            return false;

        book.Title = dto.Title;
        book.Genre = dto.Genre;
        book.PublishedYear = dto.PublishedYear;
        book.AuthorId = dto.AuthorId;

        _bookRepository.Update(book);
        await _bookRepository.SaveAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);

        if (book == null)
            return false;

        _bookRepository.Delete(book);
        await _bookRepository.SaveAsync();

        return true;
    }
}
