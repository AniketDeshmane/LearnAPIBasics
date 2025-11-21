namespace LearnAPIBasics.Models;

/// <summary>
/// Data Transfer Object for updating an existing book.
/// All properties are nullable to support partial updates (PATCH).
/// </summary>
public class UpdateBookDto
{
    public string? Title { get; set; }
    public string? Author { get; set; }
    public string? ISBN { get; set; }
    public DateTime? PublishedDate { get; set; }
    public decimal? Price { get; set; }
    public string? Description { get; set; }
}

