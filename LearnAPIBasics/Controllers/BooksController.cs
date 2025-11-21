using LearnAPIBasics.Models;
using LearnAPIBasics.Services;
using Microsoft.AspNetCore.Mvc;

namespace LearnAPIBasics.Controllers;

/// <summary>
/// Controller-based API demonstrating all HTTP methods.
/// Controllers provide a more traditional approach to building REST APIs.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[Produces("application/json")]
public class BooksController : ControllerBase
{
    private readonly IBookService _bookService;
    private readonly ILogger<BooksController> _logger;

    public BooksController(IBookService bookService, ILogger<BooksController> logger)
    {
        _bookService = bookService;
        _logger = logger;
    }

    /// <summary>
    /// GET: Retrieve all books
    /// </summary>
    /// <returns>List of all books</returns>
    /// <response code="200">Returns the list of books</response>
    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<IEnumerable<BookDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IEnumerable<BookDto>>>> GetAll()
    {
        _logger.LogInformation("Getting all books");
        var books = await _bookService.GetAllAsync();
        var bookDtos = books.Select(b => MapToDto(b));
        return Ok(ApiResponse<IEnumerable<BookDto>>.SuccessResponse(bookDtos));
    }

    /// <summary>
    /// GET: Retrieve books with pagination, filtering, and sorting
    /// </summary>
    /// <param name="pageNumber">Page number (default: 1)</param>
    /// <param name="pageSize">Number of items per page (default: 10, max: 100)</param>
    /// <param name="search">Search term for title or author</param>
    /// <param name="author">Filter by author</param>
    /// <param name="minPrice">Minimum price filter</param>
    /// <param name="maxPrice">Maximum price filter</param>
    /// <param name="sortBy">Field to sort by (title, author, price, publishedDate)</param>
    /// <param name="sortOrder">Sort order (asc or desc, default: asc)</param>
    /// <returns>Paginated list of books</returns>
    /// <response code="200">Returns the paginated list of books</response>
    [HttpGet("search")]
    [ProducesResponseType(typeof(ApiResponse<PagedResult<BookDto>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<PagedResult<BookDto>>>> GetBooksWithPagination(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] string? author = null,
        [FromQuery] decimal? minPrice = null,
        [FromQuery] decimal? maxPrice = null,
        [FromQuery] string sortBy = "title",
        [FromQuery] string sortOrder = "asc")
    {
        _logger.LogInformation("Getting books with pagination: Page {PageNumber}, Size {PageSize}", pageNumber, pageSize);

        // Validate pagination parameters
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var books = await _bookService.GetAllAsync();

        // Apply filters
        var filteredBooks = books.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            filteredBooks = filteredBooks.Where(b => 
                b.Title.ToLower().Contains(searchLower) || 
                b.Author.ToLower().Contains(searchLower));
        }

        if (!string.IsNullOrWhiteSpace(author))
        {
            filteredBooks = filteredBooks.Where(b => 
                b.Author.Contains(author, StringComparison.OrdinalIgnoreCase));
        }

        if (minPrice.HasValue)
        {
            filteredBooks = filteredBooks.Where(b => b.Price >= minPrice.Value);
        }

        if (maxPrice.HasValue)
        {
            filteredBooks = filteredBooks.Where(b => b.Price <= maxPrice.Value);
        }

        // Apply sorting
        filteredBooks = sortBy.ToLower() switch
        {
            "title" => sortOrder.ToLower() == "desc" 
                ? filteredBooks.OrderByDescending(b => b.Title)
                : filteredBooks.OrderBy(b => b.Title),
            "author" => sortOrder.ToLower() == "desc"
                ? filteredBooks.OrderByDescending(b => b.Author)
                : filteredBooks.OrderBy(b => b.Author),
            "price" => sortOrder.ToLower() == "desc"
                ? filteredBooks.OrderByDescending(b => b.Price)
                : filteredBooks.OrderBy(b => b.Price),
            "publisheddate" => sortOrder.ToLower() == "desc"
                ? filteredBooks.OrderByDescending(b => b.PublishedDate)
                : filteredBooks.OrderBy(b => b.PublishedDate),
            _ => filteredBooks.OrderBy(b => b.Title)
        };

        var totalCount = filteredBooks.Count();
        var pagedBooks = filteredBooks
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var bookDtos = pagedBooks.Select(b => MapToDto(b)).ToList();

        var result = new PagedResult<BookDto>
        {
            Items = bookDtos,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };

        return Ok(ApiResponse<PagedResult<BookDto>>.SuccessResponse(result));
    }

    /// <summary>
    /// GET: Retrieve a single book by ID
    /// </summary>
    /// <param name="id">The book ID</param>
    /// <returns>The requested book</returns>
    /// <response code="200">Returns the requested book</response>
    /// <response code="404">Book not found</response>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ApiResponse<BookDto>>> GetById(int id)
    {
        _logger.LogInformation("Getting book with ID {BookId}", id);
        var book = await _bookService.GetByIdAsync(id);
        
        if (book == null)
        {
            _logger.LogWarning("Book with ID {BookId} not found", id);
            return NotFound(ApiResponse<BookDto>.ErrorResponse($"Book with ID {id} not found"));
        }

        var bookDto = MapToDto(book);
        return Ok(ApiResponse<BookDto>.SuccessResponse(bookDto));
    }

    /// <summary>
    /// POST: Create a new book
    /// </summary>
    /// <param name="createBookDto">The book data to create</param>
    /// <returns>The created book</returns>
    /// <response code="201">Book created successfully</response>
    /// <response code="400">Invalid input data</response>
    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<BookDto>>> Create([FromBody] CreateBookDto createBookDto)
    {
        if (createBookDto == null)
        {
            return BadRequest(ApiResponse<BookDto>.ErrorResponse("Book data is required"));
        }

        _logger.LogInformation("Creating new book: {Title}", createBookDto.Title);
        var book = await _bookService.CreateAsync(createBookDto);
        var bookDto = MapToDto(book);
        
        return CreatedAtAction(
            nameof(GetById),
            new { id = book.Id },
            ApiResponse<BookDto>.SuccessResponse(bookDto, "Book created successfully"));
    }

    /// <summary>
    /// PUT: Full update of a book (replace entire resource)
    /// </summary>
    /// <param name="id">The book ID</param>
    /// <param name="updateBookDto">The complete book data</param>
    /// <returns>The updated book</returns>
    /// <response code="200">Book updated successfully</response>
    /// <response code="404">Book not found</response>
    /// <response code="400">Invalid input data</response>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<BookDto>>> Update(int id, [FromBody] UpdateBookDto updateBookDto)
    {
        if (updateBookDto == null)
        {
            return BadRequest(ApiResponse<BookDto>.ErrorResponse("Book data is required"));
        }

        _logger.LogInformation("Updating book with ID {BookId}", id);
        var existingBook = await _bookService.GetByIdAsync(id);
        
        if (existingBook == null)
        {
            _logger.LogWarning("Book with ID {BookId} not found for update", id);
            return NotFound(ApiResponse<BookDto>.ErrorResponse($"Book with ID {id} not found"));
        }

        var updatedBook = await _bookService.UpdateAsync(id, updateBookDto);
        if (updatedBook == null)
        {
            return NotFound(ApiResponse<BookDto>.ErrorResponse($"Book with ID {id} not found"));
        }

        var bookDto = MapToDto(updatedBook);
        return Ok(ApiResponse<BookDto>.SuccessResponse(bookDto, "Book updated successfully"));
    }

    /// <summary>
    /// PATCH: Partial update of a book
    /// </summary>
    /// <param name="id">The book ID</param>
    /// <param name="updateBookDto">The partial book data</param>
    /// <returns>The updated book</returns>
    /// <response code="200">Book partially updated successfully</response>
    /// <response code="404">Book not found</response>
    /// <response code="400">Invalid input data</response>
    [HttpPatch("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse<BookDto>), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ApiResponse<BookDto>>> PartiallyUpdate(int id, [FromBody] UpdateBookDto updateBookDto)
    {
        if (updateBookDto == null)
        {
            return BadRequest(ApiResponse<BookDto>.ErrorResponse("Book data is required"));
        }

        _logger.LogInformation("Partially updating book with ID {BookId}", id);
        var existingBook = await _bookService.GetByIdAsync(id);
        
        if (existingBook == null)
        {
            _logger.LogWarning("Book with ID {BookId} not found for partial update", id);
            return NotFound(ApiResponse<BookDto>.ErrorResponse($"Book with ID {id} not found"));
        }

        var updatedBook = await _bookService.UpdateAsync(id, updateBookDto);
        if (updatedBook == null)
        {
            return NotFound(ApiResponse<BookDto>.ErrorResponse($"Book with ID {id} not found"));
        }

        var bookDto = MapToDto(updatedBook);
        return Ok(ApiResponse<BookDto>.SuccessResponse(bookDto, "Book partially updated successfully"));
    }

    /// <summary>
    /// DELETE: Remove a book
    /// </summary>
    /// <param name="id">The book ID</param>
    /// <returns>No content</returns>
    /// <response code="204">Book deleted successfully</response>
    /// <response code="404">Book not found</response>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Delete(int id)
    {
        _logger.LogInformation("Deleting book with ID {BookId}", id);
        var exists = await _bookService.ExistsAsync(id);
        
        if (!exists)
        {
            _logger.LogWarning("Book with ID {BookId} not found for deletion", id);
            return NotFound(ApiResponse<object>.ErrorResponse($"Book with ID {id} not found"));
        }

        var deleted = await _bookService.DeleteAsync(id);
        if (deleted)
        {
            return NoContent();
        }

        return NotFound(ApiResponse<object>.ErrorResponse($"Book with ID {id} not found"));
    }

    /// <summary>
    /// HEAD: Get resource metadata without body
    /// </summary>
    /// <param name="id">The book ID</param>
    /// <returns>Headers only, no body</returns>
    /// <response code="200">Book exists</response>
    /// <response code="404">Book not found</response>
    [HttpHead("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult> Head(int id)
    {
        _logger.LogInformation("HEAD request for book with ID {BookId}", id);
        var exists = await _bookService.ExistsAsync(id);
        
        if (!exists)
        {
            return NotFound();
        }

        // HEAD requests return headers only, no body
        return Ok();
    }

    /// <summary>
    /// OPTIONS: Get allowed HTTP methods for a resource
    /// </summary>
    /// <param name="id">The book ID</param>
    /// <returns>Allowed methods in Allow header</returns>
    /// <response code="200">Returns allowed methods</response>
    [HttpOptions("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult Options(int id)
    {
        _logger.LogInformation("OPTIONS request for book with ID {BookId}", id);
        Response.Headers.Append("Allow", "GET, PUT, PATCH, DELETE, HEAD, OPTIONS");
        return Ok();
    }

    /// <summary>
    /// Helper method to map Book entity to BookDto.
    /// </summary>
    private static BookDto MapToDto(Book book)
    {
        return new BookDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            ISBN = book.ISBN,
            PublishedDate = book.PublishedDate,
            Price = book.Price,
            Description = book.Description,
            CreatedAt = book.CreatedAt,
            UpdatedAt = book.UpdatedAt
        };
    }
}

