using LearnAPIBasics.Models;
using LearnAPIBasics.Services;
using Microsoft.AspNetCore.Mvc;

namespace LearnAPIBasics.Controllers.v2;

/// <summary>
/// Version 2 of the Books API controller.
/// Demonstrates API versioning with URL-based and header-based approaches.
/// This version includes enhanced features like HATEOAS links.
/// </summary>
[ApiController]
[ApiVersion("2.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class BooksV2Controller : ControllerBase
{
    private readonly IBookService _bookService;
    private readonly ILogger<BooksV2Controller> _logger;

    public BooksV2Controller(IBookService bookService, ILogger<BooksV2Controller> logger)
    {
        _bookService = bookService;
        _logger = logger;
    }

    /// <summary>
    /// GET: Retrieve all books (Version 2 with HATEOAS links)
    /// </summary>
    /// <returns>List of all books with hypermedia links</returns>
    /// <response code="200">Returns the list of books with links</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<BookDtoWithLinks>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<BookDtoWithLinks>>>> GetAll()
    {
        _logger.LogInformation("Getting all books (v2)");
        var books = await _bookService.GetAllAsync();
        var bookDtos = books.Select(b => MapToDtoWithLinks(b));
        return Ok(ApiResponse<IEnumerable<BookDtoWithLinks>>.SuccessResponse(bookDtos));
    }

    /// <summary>
    /// GET: Retrieve a single book by ID (Version 2 with HATEOAS links)
    /// </summary>
    /// <param name="id">The book ID</param>
    /// <returns>The requested book with hypermedia links</returns>
    /// <response code="200">Returns the requested book with links</response>
    /// <response code="404">Book not found</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<BookDtoWithLinks>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<BookDtoWithLinks>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<BookDtoWithLinks>>> GetById(int id)
    {
        _logger.LogInformation("Getting book with ID {BookId} (v2)", id);
        var book = await _bookService.GetByIdAsync(id);
        
        if (book == null)
        {
            _logger.LogWarning("Book with ID {BookId} not found (v2)", id);
            return NotFound(ApiResponse<BookDtoWithLinks>.ErrorResponse($"Book with ID {id} not found"));
        }

        var bookDto = MapToDtoWithLinks(book);
        return Ok(ApiResponse<BookDtoWithLinks>.SuccessResponse(bookDto));
    }

    /// <summary>
    /// POST: Create a new book (Version 2)
    /// </summary>
    /// <param name="createBookDto">The book data to create</param>
    /// <returns>The created book with hypermedia links</returns>
    /// <response code="201">Book created successfully</response>
    /// <response code="400">Invalid input data</response>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<BookDtoWithLinks>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<BookDtoWithLinks>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<BookDtoWithLinks>>> Create([FromBody] CreateBookDto createBookDto)
    {
        if (createBookDto == null)
        {
            return BadRequest(ApiResponse<BookDtoWithLinks>.ErrorResponse("Book data is required"));
        }

        _logger.LogInformation("Creating new book: {Title} (v2)", createBookDto.Title);
        var book = await _bookService.CreateAsync(createBookDto);
        var bookDto = MapToDtoWithLinks(book);
        
        return CreatedAtAction(
            nameof(GetById),
            new { id = book.Id, version = "2.0" },
            ApiResponse<BookDtoWithLinks>.SuccessResponse(bookDto, "Book created successfully"));
    }

    /// <summary>
    /// Helper method to map Book entity to BookDtoWithLinks (includes HATEOAS links).
    /// </summary>
    private BookDtoWithLinks MapToDtoWithLinks(Book book)
    {
        var baseUrl = $"{Request.Scheme}://{Request.Host}";
        var version = "2.0";

        var dto = new BookDtoWithLinks
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            ISBN = book.ISBN,
            PublishedDate = book.PublishedDate,
            Price = book.Price,
            Description = book.Description,
            CreatedAt = book.CreatedAt,
            UpdatedAt = book.UpdatedAt,
            Links = new List<Link>
            {
                new($"{baseUrl}/api/v{version}/books/{book.Id}", "self", "GET"),
                new($"{baseUrl}/api/v{version}/books/{book.Id}", "update", "PUT"),
                new($"{baseUrl}/api/v{version}/books/{book.Id}", "partial-update", "PATCH"),
                new($"{baseUrl}/api/v{version}/books/{book.Id}", "delete", "DELETE")
            }
        };

        return dto;
    }
}

