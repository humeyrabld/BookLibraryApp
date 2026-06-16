using BookLibrary.Api.DTOs;
using BookLibrary.Api.Interfaces;
using BookLibrary.Api.Models;
using BookLibrary.Api.Services;
using NSubstitute;

namespace BookLibrary.Tests;

public class BookServiceTests
{
    [Fact]
    public async Task GetAllAsync_ShouldReturnAllBooks()
    {
        // Arrange
        var repository = Substitute.For<IGenericRepository<Book>>();

        repository.GetAllAsync().Returns(new List<Book>
        {
            new Book { Id = 1, Title = "Book 1", Genre = "Fantasy", PublishedYear = 2000, AuthorId = 1 },
            new Book { Id = 2, Title = "Book 2", Genre = "Drama", PublishedYear = 2005, AuthorId = 1 }
        });

        var service = new BookService(repository);

        // Act
        var result = await service.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetByIdAsync_WhenBookExists_ShouldReturnBook()
    {
        // Arrange
        var repository = Substitute.For<IGenericRepository<Book>>();

        repository.GetByIdAsync(1).Returns(new Book
        {
            Id = 1,
            Title = "It Ends With Us",
            Genre = "Love",
            PublishedYear = 2016,
            AuthorId = 1
        });

        var service = new BookService(repository);

        // Act
        var result = await service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("It Ends With Us", result!.Title);
    }

    [Fact]
    public async Task GetByIdAsync_WhenBookDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        var repository = Substitute.For<IGenericRepository<Book>>();

        repository.GetByIdAsync(99).Returns((Book?)null);

        var service = new BookService(repository);

        // Act
        var result = await service.GetByIdAsync(99);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task CreateAsync_ShouldAddBookAndSave()
    {
        // Arrange
        var repository = Substitute.For<IGenericRepository<Book>>();
        var service = new BookService(repository);

        var dto = new CreateBookDto
        {
            Title = "New Book",
            Genre = "Romance",
            PublishedYear = 2020,
            AuthorId = 1
        };

        // Act
        var result = await service.CreateAsync(dto);

        // Assert
        Assert.Equal("New Book", result.Title);
        await repository.Received(1).AddAsync(Arg.Any<Book>());
        await repository.Received(1).SaveAsync();
    }

    [Fact]
    public async Task UpdateAsync_WhenBookExists_ShouldReturnTrue()
    {
        // Arrange
        var repository = Substitute.For<IGenericRepository<Book>>();

        repository.GetByIdAsync(1).Returns(new Book
        {
            Id = 1,
            Title = "Old Title",
            Genre = "Old Genre",
            PublishedYear = 2000,
            AuthorId = 1
        });

        var service = new BookService(repository);

        var dto = new CreateBookDto
        {
            Title = "Updated Title",
            Genre = "Updated Genre",
            PublishedYear = 2024,
            AuthorId = 1
        };

        // Act
        var result = await service.UpdateAsync(1, dto);

        // Assert
        Assert.True(result);
        repository.Received(1).Update(Arg.Any<Book>());
        await repository.Received(1).SaveAsync();
    }

    [Fact]
    public async Task UpdateAsync_WhenBookDoesNotExist_ShouldReturnFalse()
    {
        // Arrange
        var repository = Substitute.For<IGenericRepository<Book>>();

        repository.GetByIdAsync(99).Returns((Book?)null);

        var service = new BookService(repository);

        var dto = new CreateBookDto
        {
            Title = "Updated Title",
            Genre = "Updated Genre",
            PublishedYear = 2024,
            AuthorId = 1
        };

        // Act
        var result = await service.UpdateAsync(99, dto);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_WhenBookExists_ShouldReturnTrue()
    {
        // Arrange
        var repository = Substitute.For<IGenericRepository<Book>>();

        repository.GetByIdAsync(1).Returns(new Book
        {
            Id = 1,
            Title = "Book To Delete",
            Genre = "Drama",
            PublishedYear = 2001,
            AuthorId = 1
        });

        var service = new BookService(repository);

        // Act
        var result = await service.DeleteAsync(1);

        // Assert
        Assert.True(result);
        repository.Received(1).Delete(Arg.Any<Book>());
        await repository.Received(1).SaveAsync();
    }
}
