namespace LearnAPIBasics.Models;

/// <summary>
/// Base class for resources that include HATEOAS links.
/// Enables self-discovery and navigation in RESTful APIs.
/// </summary>
public class ResourceWithLinks
{
    public List<Link> Links { get; set; } = new();
}

