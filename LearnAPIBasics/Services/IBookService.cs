using LearnAPIBasics.Models;

namespace LearnAPIBasics.Services;

/// <summary>
/// Interface for book service operations.
/// Defines the contract for book-related business logic.
/// </summary>
public interface IBookService
{
    Task<IEnumerable<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(int id);
    Task<Book> CreateAsync(CreateBookDto createBookDto);
    Task<Book?> UpdateAsync(int id, UpdateBookDto updateBookDto);
    Task<bool> DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}

