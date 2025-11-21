using LearnAPIBasics.Models;

namespace LearnAPIBasics.Services;

/// <summary>
/// In-memory implementation of IBookService.
/// Uses a thread-safe list to store books in memory.
/// Perfect for learning and testing without database setup.
/// </summary>
public class InMemoryBookService : IBookService
{
    private readonly List<Book> _books = new();
    private int _nextId = 1;
    private readonly object _lock = new();

    public InMemoryBookService()
    {
        // Seed with some initial data for demonstration
        SeedData();
    }

    public Task<IEnumerable<Book>> GetAllAsync()
    {
        lock (_lock)
        {
            return Task.FromResult<IEnumerable<Book>>(_books.ToList());
        }
    }

    public Task<Book?> GetByIdAsync(int id)
    {
        lock (_lock)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            return Task.FromResult(book);
        }
    }

    public Task<Book> CreateAsync(CreateBookDto createBookDto)
    {
        lock (_lock)
        {
            var book = new Book
            {
                Id = _nextId++,
                Title = createBookDto.Title,
                Author = createBookDto.Author,
                ISBN = createBookDto.ISBN,
                PublishedDate = createBookDto.PublishedDate,
                Price = createBookDto.Price,
                Description = createBookDto.Description,
                CreatedAt = DateTime.UtcNow
            };

            _books.Add(book);
            return Task.FromResult(book);
        }
    }

    public Task<Book?> UpdateAsync(int id, UpdateBookDto updateBookDto)
    {
        lock (_lock)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return Task.FromResult<Book?>(null);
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
            return Task.FromResult<Book?>(book);
        }
    }

    public Task<bool> DeleteAsync(int id)
    {
        lock (_lock)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null)
            {
                return Task.FromResult(false);
            }

            _books.Remove(book);
            return Task.FromResult(true);
        }
    }

    public Task<bool> ExistsAsync(int id)
    {
        lock (_lock)
        {
            return Task.FromResult(_books.Any(b => b.Id == id));
        }
    }

    private void SeedData()
    {
        _books.AddRange(new[]
        {
            new Book
            {
                Id = _nextId++,
                Title = "Clean Code",
                Author = "Robert C. Martin",
                ISBN = "978-0132350884",
                PublishedDate = new DateTime(2008, 8, 11),
                Price = 47.99m,
                Description = "A Handbook of Agile Software Craftsmanship",
                CreatedAt = DateTime.UtcNow.AddDays(-30)
            },
            new Book
            {
                Id = _nextId++,
                Title = "The Pragmatic Programmer",
                Author = "Andrew Hunt, David Thomas",
                ISBN = "978-0201616224",
                PublishedDate = new DateTime(1999, 10, 20),
                Price = 39.99m,
                Description = "Your Journey to Mastery",
                CreatedAt = DateTime.UtcNow.AddDays(-25)
            },
            new Book
            {
                Id = _nextId++,
                Title = "Design Patterns",
                Author = "Gang of Four",
                ISBN = "978-0201633610",
                PublishedDate = new DateTime(1994, 10, 21),
                Price = 54.99m,
                Description = "Elements of Reusable Object-Oriented Software",
                CreatedAt = DateTime.UtcNow.AddDays(-20)
            }
        });
    }
}

