using LearnAPIBasics.Models;
using LearnAPIBasics.Services;
using Microsoft.AspNetCore.Mvc;

namespace LearnAPIBasics.MinimalApis;

/// <summary>
/// Minimal API endpoints demonstrating all HTTP methods.
/// Minimal APIs provide a lightweight alternative to controllers.
/// </summary>
public static class BasicEndpoints
{
    /// <summary>
    /// Maps all basic HTTP method endpoints for books.
    /// </summary>
    public static void MapBasicEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/minimal/books")
            .WithTags("Minimal APIs - Books");

        // GET - Retrieve all books
        group.MapGet("/", async (IBookService bookService) =>
        {
            var books = await bookService.GetAllAsync();
            var bookDtos = books.Select(b => MapToDto(b));
            return Results.Ok(ApiResponse<IEnumerable<BookDto>>.SuccessResponse(bookDtos));
        })
        .WithName("GetAllBooks")
        .WithSummary("Get all books")
        .WithDescription("Retrieves a list of all books in the system")
        .Produces<ApiResponse<IEnumerable<BookDto>>>(StatusCodes.Status200OK);

        // GET - Retrieve a single book by ID
        group.MapGet("/{id:int}", async (int id, IBookService bookService) =>
        {
            var book = await bookService.GetByIdAsync(id);
            if (book == null)
            {
                return Results.NotFound(ApiResponse<BookDto>.ErrorResponse($"Book with ID {id} not found"));
            }

            var bookDto = MapToDto(book);
            return Results.Ok(ApiResponse<BookDto>.SuccessResponse(bookDto));
        })
        .WithName("GetBookById")
        .WithSummary("Get book by ID")
        .WithDescription("Retrieves a specific book by its ID")
        .Produces<ApiResponse<BookDto>>(StatusCodes.Status200OK)
        .Produces<ApiResponse<BookDto>>(StatusCodes.Status404NotFound);

        // POST - Create a new book
        group.MapPost("/", async ([FromBody] CreateBookDto createBookDto, IBookService bookService) =>
        {
            if (createBookDto == null)
            {
                return Results.BadRequest(ApiResponse<BookDto>.ErrorResponse("Book data is required"));
            }

            var book = await bookService.CreateAsync(createBookDto);
            var bookDto = MapToDto(book);
            return Results.Created($"/api/minimal/books/{book.Id}", 
                ApiResponse<BookDto>.SuccessResponse(bookDto, "Book created successfully"));
        })
        .WithName("CreateBook")
        .WithSummary("Create a new book")
        .WithDescription("Creates a new book in the system")
        .Accepts<CreateBookDto>("application/json")
        .Produces<ApiResponse<BookDto>>(StatusCodes.Status201Created)
        .Produces<ApiResponse<BookDto>>(StatusCodes.Status400BadRequest);

        // PUT - Full update of a book (replace entire resource)
        group.MapPut("/{id:int}", async (int id, [FromBody] UpdateBookDto updateBookDto, IBookService bookService) =>
        {
            if (updateBookDto == null)
            {
                return Results.BadRequest(ApiResponse<BookDto>.ErrorResponse("Book data is required"));
            }

            // For PUT, we expect all fields to be provided (full replacement)
            // In a real scenario, you might want to validate that all required fields are present
            var existingBook = await bookService.GetByIdAsync(id);
            if (existingBook == null)
            {
                return Results.NotFound(ApiResponse<BookDto>.ErrorResponse($"Book with ID {id} not found"));
            }

            var updatedBook = await bookService.UpdateAsync(id, updateBookDto);
            if (updatedBook == null)
            {
                return Results.NotFound(ApiResponse<BookDto>.ErrorResponse($"Book with ID {id} not found"));
            }

            var bookDto = MapToDto(updatedBook);
            return Results.Ok(ApiResponse<BookDto>.SuccessResponse(bookDto, "Book updated successfully"));
        })
        .WithName("UpdateBook")
        .WithSummary("Update a book (full update)")
        .WithDescription("Performs a full update of a book, replacing all fields")
        .Accepts<UpdateBookDto>("application/json")
        .Produces<ApiResponse<BookDto>>(StatusCodes.Status200OK)
        .Produces<ApiResponse<BookDto>>(StatusCodes.Status404NotFound)
        .Produces<ApiResponse<BookDto>>(StatusCodes.Status400BadRequest);

        // PATCH - Partial update of a book
        group.MapPatch("/{id:int}", async (int id, [FromBody] UpdateBookDto updateBookDto, IBookService bookService) =>
        {
            if (updateBookDto == null)
            {
                return Results.BadRequest(ApiResponse<BookDto>.ErrorResponse("Book data is required"));
            }

            var existingBook = await bookService.GetByIdAsync(id);
            if (existingBook == null)
            {
                return Results.NotFound(ApiResponse<BookDto>.ErrorResponse($"Book with ID {id} not found"));
            }

            var updatedBook = await bookService.UpdateAsync(id, updateBookDto);
            if (updatedBook == null)
            {
                return Results.NotFound(ApiResponse<BookDto>.ErrorResponse($"Book with ID {id} not found"));
            }

            var bookDto = MapToDto(updatedBook);
            return Results.Ok(ApiResponse<BookDto>.SuccessResponse(bookDto, "Book partially updated successfully"));
        })
        .WithName("PartiallyUpdateBook")
        .WithSummary("Partially update a book")
        .WithDescription("Performs a partial update of a book, updating only provided fields")
        .Accepts<UpdateBookDto>("application/json")
        .Produces<ApiResponse<BookDto>>(StatusCodes.Status200OK)
        .Produces<ApiResponse<BookDto>>(StatusCodes.Status404NotFound)
        .Produces<ApiResponse<BookDto>>(StatusCodes.Status400BadRequest);

        // DELETE - Remove a book
        group.MapDelete("/{id:int}", async (int id, IBookService bookService) =>
        {
            var exists = await bookService.ExistsAsync(id);
            if (!exists)
            {
                return Results.NotFound(ApiResponse<object>.ErrorResponse($"Book with ID {id} not found"));
            }

            var deleted = await bookService.DeleteAsync(id);
            if (deleted)
            {
                return Results.NoContent();
            }

            return Results.NotFound(ApiResponse<object>.ErrorResponse($"Book with ID {id} not found"));
        })
        .WithName("DeleteBook")
        .WithSummary("Delete a book")
        .WithDescription("Deletes a book from the system")
        .Produces(StatusCodes.Status204NoContent)
        .Produces<ApiResponse<object>>(StatusCodes.Status404NotFound);

        // HEAD - Get resource metadata without body
        group.MapMethods("/{id:int}", new[] { "HEAD" }, async (int id, IBookService bookService) =>
        {
            var exists = await bookService.ExistsAsync(id);
            if (!exists)
            {
                return Results.NotFound();
            }

            // HEAD requests return headers only, no body
            return Results.Ok();
        })
        .WithName("HeadBook")
        .WithSummary("Check if book exists (HEAD)")
        .WithDescription("Returns metadata about a book without the response body")
        .ExcludeFromDescription(); // Hide from Swagger as HEAD is less common

        // OPTIONS - Get allowed HTTP methods for a resource
        group.MapMethods("/{id:int}", new[] { "OPTIONS" }, (int id, HttpContext context) =>
        {
            // Return allowed methods in Allow header
            context.Response.Headers.Append("Allow", "GET, PUT, PATCH, DELETE, HEAD, OPTIONS");
            return Results.Ok();
        })
        .WithName("OptionsBook")
        .WithSummary("Get allowed methods for a book (OPTIONS)")
        .WithDescription("Returns the HTTP methods allowed for a book resource")
        .ExcludeFromDescription(); // Hide from Swagger as OPTIONS is less common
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

