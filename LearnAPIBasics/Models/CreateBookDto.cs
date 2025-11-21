namespace LearnAPIBasics.Models;

/// <summary>
/// Data Transfer Object for creating a new book.
/// Contains only the fields required to create a book.
/// </summary>
public class CreateBookDto
{
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? ISBN { get; set; }
    public DateTime PublishedDate { get; set; }
    public decimal Price { get; set; }
    public string? Description { get; set; }
}

