namespace LearnAPIBasics.Models;

/// <summary>
/// Represents a hypermedia link for HATEOAS (Hypermedia as the Engine of Application State).
/// Allows clients to discover available actions dynamically.
/// </summary>
public class Link
{
    public string Href { get; set; } = string.Empty;
    public string Rel { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;

    public Link(string href, string rel, string method)
    {
        Href = href;
        Rel = rel;
        Method = method;
    }
}

