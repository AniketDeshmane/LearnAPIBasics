using LearnAPIBasics.Models;
using Microsoft.Extensions.Caching.Memory;

namespace LearnAPIBasics.Services;

/// <summary>
/// Cached wrapper around IBookService.
/// Demonstrates memory caching and cache invalidation strategies.
/// </summary>
public class CachedBookService : IBookService
{
    private readonly IBookService _bookService;
    private readonly IMemoryCache _cache;
    private readonly ILogger<CachedBookService> _logger;
    private const string AllBooksCacheKey = "all_books";
    private static readonly TimeSpan CacheExpiration = TimeSpan.FromMinutes(5);

    public CachedBookService(IBookService bookService, IMemoryCache cache, ILogger<CachedBookService> logger)
    {
        _bookService = bookService;
        _cache = cache;
        _logger = logger;
    }

    public async Task<IEnumerable<Book>> GetAllAsync()
    {
        if (_cache.TryGetValue(AllBooksCacheKey, out IEnumerable<Book>? cachedBooks))
        {
            _logger.LogInformation("Retrieved books from cache");
            return cachedBooks!;
        }

        _logger.LogInformation("Cache miss - fetching books from service");
        var books = await _bookService.GetAllAsync();
        var booksList = books.ToList();

        var cacheOptions = new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = CacheExpiration,
            SlidingExpiration = TimeSpan.FromMinutes(2),
            Priority = CacheItemPriority.Normal
        };

        _cache.Set(AllBooksCacheKey, booksList, cacheOptions);
        return booksList;
    }

    public async Task<Book?> GetByIdAsync(int id)
    {
        var cacheKey = $"book_{id}";
        
        if (_cache.TryGetValue(cacheKey, out Book? cachedBook))
        {
            _logger.LogInformation("Retrieved book {BookId} from cache", id);
            return cachedBook;
        }

        _logger.LogInformation("Cache miss - fetching book {BookId} from service", id);
        var book = await _bookService.GetByIdAsync(id);
        
        if (book != null)
        {
            var cacheOptions = new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = CacheExpiration,
                SlidingExpiration = TimeSpan.FromMinutes(2),
                Priority = CacheItemPriority.Normal
            };

            _cache.Set(cacheKey, book, cacheOptions);
        }

        return book;
    }

    public async Task<Book> CreateAsync(CreateBookDto createBookDto)
    {
        var book = await _bookService.CreateAsync(createBookDto);
        
        // Invalidate cache after create
        InvalidateCache();
        _logger.LogInformation("Created book {BookId} and invalidated cache", book.Id);
        
        return book;
    }

    public async Task<Book?> UpdateAsync(int id, UpdateBookDto updateBookDto)
    {
        var book = await _bookService.UpdateAsync(id, updateBookDto);
        
        // Invalidate cache after update
        InvalidateCache();
        _logger.LogInformation("Updated book {BookId} and invalidated cache", id);
        
        return book;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var deleted = await _bookService.DeleteAsync(id);
        
        if (deleted)
        {
            // Invalidate cache after delete
            InvalidateCache();
            _logger.LogInformation("Deleted book {BookId} and invalidated cache", id);
        }
        
        return deleted;
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _bookService.ExistsAsync(id);
    }

    /// <summary>
    /// Invalidates all book-related cache entries.
    /// </summary>
    private void InvalidateCache()
    {
        _cache.Remove(AllBooksCacheKey);
        // In a real scenario, you might want to track individual book cache keys
        // and remove them specifically, or use cache tags/regions
        _logger.LogInformation("Cache invalidated");
    }
}

