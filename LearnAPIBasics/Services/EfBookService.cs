using LearnAPIBasics.Data;
using LearnAPIBasics.Models;
using Microsoft.EntityFrameworkCore;

namespace LearnAPIBasics.Services;

/// <summary>
/// Entity Framework Core implementation of IBookService.
/// Uses SQLite database for persistent storage.
/// </summary>
public class EfBookService : IBookService
{
    private readonly AppDbContext _context;
    private readonly ILogger<EfBookService> _logger;

    public EfBookService(AppDbContext context, ILogger<EfBookService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        return await _context.Books.ToListAsync();
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        return await _context.Books.FindAsync(id);
    }

    public async Task<Book> CreateAsync(CreateBookDto createBookDto)
    {
        var book = new Book
        {
            Title = createBookDto.Title,
            Author = createBookDto.Author,
            ISBN = createBookDto.ISBN,
            PublishedDate = createBookDto.PublishedDate,
            Price = createBookDto.Price,
            Description = createBookDto.Description,
            CreatedAt = DateTime.UtcNow
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Created book with ID {BookId}", book.Id);
        return book;
    }

    public async Task<Book?> UpdateAsync(int id, UpdateBookDto updateBookDto)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null)
        {
            return null;
        }

        // Update only provided fields (supports partial updates)
        if (updateBookDto.Title != null)
            book.Title = updateBookDto.Title;
        if (updateBookDto.Author != null)
            book.Author = updateBookDto.Author;
        if (updateBookDto.ISBN != null)
            book.ISBN = updateBookDto.ISBN;
        if (updateBookDto.PublishedDate.HasValue)
            book.PublishedDate = updateBookDto.PublishedDate.Value;
        if (updateBookDto.Price.HasValue)
            book.Price = updateBookDto.Price.Value;
        if (updateBookDto.Description != null)
            book.Description = updateBookDto.Description;

        book.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        _logger.LogInformation("Updated book with ID {BookId}", id);
        return book;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null)
        {
            return false;
        }

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        _logger.LogInformation("Deleted book with ID {BookId}", id);
        return true;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Books.AnyAsync(b => b.Id == id);
    }
}

