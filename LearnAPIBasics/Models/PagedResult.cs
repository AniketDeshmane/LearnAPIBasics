namespace LearnAPIBasics.Models;

/// <summary>
/// Represents a paginated result set.
/// Used for endpoints that return collections with pagination support.
/// </summary>
/// <typeparam name="T">The type of items in the collection</typeparam>
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalCount { get; set; }
    public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}

