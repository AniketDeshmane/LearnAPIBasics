namespace LearnAPIBasics.Models;

/// <summary>
/// Book DTO with HATEOAS links for advanced RESTful API patterns.
/// Demonstrates how to add hypermedia links to resources.
/// </summary>
public class BookDtoWithLinks : BookDto
{
    public List<Link> Links { get; set; } = new();
}

