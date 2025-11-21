# Learn API Basics - ASP.NET Core Web API Learning Project

A comprehensive learning resource for building RESTful Web APIs using ASP.NET Core. This project demonstrates everything from basic HTTP methods to advanced API concepts, following RESTful principles and best practices.

## 📚 Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Project Structure](#project-structure)
- [Learning Progression](#learning-progression)
- [API Endpoints](#api-endpoints)
- [Key Concepts Demonstrated](#key-concepts-demonstrated)
- [Testing the API](#testing-the-api)
- [Advanced Topics](#advanced-topics)

## 🎯 Overview

This project is designed to teach you everything about building RESTful Web APIs with ASP.NET Core, from the basics to advanced patterns. It includes:

- **All HTTP Methods**: GET, POST, PUT, PATCH, DELETE, HEAD, OPTIONS
- **Two API Styles**: Minimal APIs and Controller-based APIs
- **Data Storage**: Both in-memory and Entity Framework Core with SQLite
- **Advanced Features**: Validation, error handling, pagination, versioning, caching, rate limiting, and HATEOAS

## ✨ Features

### Basic Features
- ✅ All HTTP methods (GET, POST, PUT, PATCH, DELETE, HEAD, OPTIONS)
- ✅ Minimal API endpoints
- ✅ Controller-based endpoints
- ✅ Data Transfer Objects (DTOs)
- ✅ Standardized API responses

### Intermediate Features
- ✅ FluentValidation for input validation
- ✅ Global exception handling
- ✅ Custom middleware
- ✅ Entity Framework Core integration
- ✅ Async/await patterns

### Advanced Features
- ✅ API versioning (URL and header-based)
- ✅ Pagination, filtering, and sorting
- ✅ Response caching and memory caching
- ✅ Rate limiting
- ✅ HATEOAS (Hypermedia as the Engine of Application State)
- ✅ Swagger/OpenAPI documentation with XML comments

## 📋 Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (10.0 or later)
- A code editor (Visual Studio, VS Code, or Rider)
- Basic knowledge of C# and HTTP

## 🚀 Getting Started

### 1. Clone or Download the Project

```bash
cd LearnAPIBasics
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Run the Application

```bash
dotnet run --project LearnAPIBasics/LearnAPIBasics.csproj
```

The API will be available at:
- **HTTPS**: `https://localhost:7xxx` (port shown in console)
- **HTTP**: `http://localhost:5xxx` (port shown in console)
- **Swagger UI**: Navigate to the root URL (configured in Program.cs)

### 4. Access Swagger Documentation

Once the application is running, open your browser and navigate to the root URL. Swagger UI will display all available endpoints with interactive documentation.

## 📁 Project Structure

```
LearnAPIBasics/
├── LearnAPIBasics/
│   ├── Controllers/          # Controller-based API examples
│   │   ├── BooksController.cs      # v1 API
│   │   └── v2/
│   │       └── BooksV2Controller.cs # v2 API with HATEOAS
│   ├── MinimalApis/         # Minimal API examples
│   │   └── BasicEndpoints.cs
│   ├── Models/              # Data models and DTOs
│   │   ├── Book.cs
│   │   ├── BookDto.cs
│   │   ├── CreateBookDto.cs
│   │   ├── UpdateBookDto.cs
│   │   ├── ApiResponse.cs
│   │   ├── PagedResult.cs
│   │   └── Link.cs (for HATEOAS)
│   ├── Services/            # Business logic
│   │   ├── IBookService.cs
│   │   ├── InMemoryBookService.cs
│   │   ├── EfBookService.cs
│   │   └── CachedBookService.cs
│   ├── Data/                # EF Core
│   │   └── AppDbContext.cs
│   ├── Middleware/          # Custom middleware
│   │   ├── ExceptionHandlingMiddleware.cs
│   │   └── RateLimitingMiddleware.cs
│   ├── Filters/             # Action filters
│   │   └── ValidationFilter.cs
│   ├── Validators/          # FluentValidation
│   │   ├── CreateBookDtoValidator.cs
│   │   └── UpdateBookDtoValidator.cs
│   └── Program.cs          # Application configuration
└── README.md
```

## 📖 Learning Progression

### Level 1: Basics (Start Here)

1. **Understanding HTTP Methods**
   - Study `MinimalApis/BasicEndpoints.cs` and `Controllers/BooksController.cs`
   - Learn the difference between GET, POST, PUT, PATCH, DELETE
   - Understand when to use each method

2. **Request and Response**
   - Examine the DTOs in `Models/`
   - Understand how `ApiResponse<T>` standardizes responses
   - Learn about status codes (200, 201, 204, 400, 404, 500)

3. **Minimal APIs vs Controllers**
   - Compare `MinimalApis/BasicEndpoints.cs` with `Controllers/BooksController.cs`
   - Understand when to use each approach

### Level 2: Intermediate

4. **Data Access**
   - Study `Services/InMemoryBookService.cs` (in-memory storage)
   - Study `Services/EfBookService.cs` (database storage)
   - Learn about the Repository pattern

5. **Validation**
   - Examine `Validators/CreateBookDtoValidator.cs`
   - Understand FluentValidation rules
   - See how `Filters/ValidationFilter.cs` applies validation

6. **Error Handling**
   - Study `Middleware/ExceptionHandlingMiddleware.cs`
   - Learn about global exception handling
   - Understand standardized error responses

### Level 3: Advanced

7. **Pagination and Filtering**
   - Examine the `GetBooksWithPagination` method in `BooksController.cs`
   - Learn about query parameters
   - Understand `PagedResult<T>` model

8. **API Versioning**
   - Compare `Controllers/BooksController.cs` (v1) with `Controllers/v2/BooksV2Controller.cs` (v2)
   - Learn URL-based and header-based versioning
   - Understand backward compatibility

9. **Caching**
   - Study `Services/CachedBookService.cs`
   - Learn about memory caching
   - Understand cache invalidation strategies

10. **Rate Limiting**
    - Examine `Middleware/RateLimitingMiddleware.cs`
    - Learn about request throttling
    - Understand rate limit headers

11. **HATEOAS**
    - Study `Controllers/v2/BooksV2Controller.cs`
    - Learn about hypermedia links
    - Understand self-discovery in REST APIs

## 🔌 API Endpoints

### Minimal API Endpoints

Base URL: `/api/minimal/books`

- `GET /api/minimal/books` - Get all books
- `GET /api/minimal/books/{id}` - Get book by ID
- `POST /api/minimal/books` - Create a new book
- `PUT /api/minimal/books/{id}` - Full update
- `PATCH /api/minimal/books/{id}` - Partial update
- `DELETE /api/minimal/books/{id}` - Delete a book
- `HEAD /api/minimal/books/{id}` - Check if book exists
- `OPTIONS /api/minimal/books/{id}` - Get allowed methods

### Controller-based API (v1)

Base URL: `/api/v1/books`

- `GET /api/v1/books` - Get all books
- `GET /api/v1/books/{id}` - Get book by ID
- `GET /api/v1/books/search` - Get books with pagination/filtering
- `POST /api/v1/books` - Create a new book
- `PUT /api/v1/books/{id}` - Full update
- `PATCH /api/v1/books/{id}` - Partial update
- `DELETE /api/v1/books/{id}` - Delete a book
- `HEAD /api/v1/books/{id}` - Check if book exists
- `OPTIONS /api/v1/books/{id}` - Get allowed methods

### Controller-based API (v2) - With HATEOAS

Base URL: `/api/v2/books`

- `GET /api/v2/books` - Get all books (with links)
- `GET /api/v2/books/{id}` - Get book by ID (with links)
- `POST /api/v2/books` - Create a new book

## 🎓 Key Concepts Demonstrated

### 1. HTTP Methods

- **GET**: Retrieve resources (idempotent, safe)
- **POST**: Create new resources
- **PUT**: Full resource replacement (idempotent)
- **PATCH**: Partial resource update
- **DELETE**: Remove resources (idempotent)
- **HEAD**: Get metadata without body
- **OPTIONS**: Discover allowed methods

### 2. RESTful Principles

- Resource-based URLs
- Proper HTTP status codes
- Stateless communication
- HATEOAS (in v2)
- Content negotiation

### 3. Data Transfer Objects (DTOs)

- Separation of concerns
- `CreateBookDto` - for creation
- `UpdateBookDto` - for updates (supports partial)
- `BookDto` - for responses

### 4. Validation

- FluentValidation for complex rules
- Model validation attributes
- Custom validation logic

### 5. Error Handling

- Global exception middleware
- Standardized error responses
- Proper HTTP status codes

### 6. API Versioning

- URL-based: `/api/v1/books`, `/api/v2/books`
- Header-based: `X-API-Version: 2.0`
- Backward compatibility

### 7. Caching

- Memory caching
- Cache invalidation
- Cache expiration strategies

### 8. Rate Limiting

- Per-IP rate limiting
- Configurable limits
- Rate limit headers

## 🧪 Testing the API

### Using Swagger UI

1. Run the application
2. Navigate to the root URL
3. Use the interactive Swagger UI to test endpoints

### Using curl

```bash
# Get all books
curl https://localhost:7xxx/api/v1/books

# Get a specific book
curl https://localhost:7xxx/api/v1/books/1

# Create a book
curl -X POST https://localhost:7xxx/api/v1/books \
  -H "Content-Type: application/json" \
  -d '{"title":"New Book","author":"Author Name","publishedDate":"2024-01-01","price":29.99}'

# Update a book (PUT - full update)
curl -X PUT https://localhost:7xxx/api/v1/books/1 \
  -H "Content-Type: application/json" \
  -d '{"title":"Updated Title","author":"Updated Author","publishedDate":"2024-01-01","price":39.99}'

# Partial update (PATCH)
curl -X PATCH https://localhost:7xxx/api/v1/books/1 \
  -H "Content-Type: application/json" \
  -d '{"price":49.99}'

# Delete a book
curl -X DELETE https://localhost:7xxx/api/v1/books/1

# Search with pagination
curl "https://localhost:7xxx/api/v1/books/search?pageNumber=1&pageSize=10&sortBy=title&sortOrder=asc"
```

### Using Postman

Import the OpenAPI/Swagger specification from the Swagger endpoint and use Postman's collection runner.

## 🔧 Advanced Topics

### Switching Data Storage

In `Program.cs`, you can switch between storage implementations:

```csharp
// In-memory (default)
builder.Services.AddSingleton<IBookService, InMemoryBookService>();

// Entity Framework Core
builder.Services.AddScoped<IBookService, EfBookService>();

// Cached (wraps another service)
builder.Services.AddSingleton<IBookService>(sp => 
    new CachedBookService(
        new InMemoryBookService(), 
        sp.GetRequiredService<IMemoryCache>(),
        sp.GetRequiredService<ILogger<CachedBookService>>()));
```

### Database Migrations (EF Core)

If using EF Core:

```bash
# Create a migration
dotnet ef migrations add InitialCreate --project LearnAPIBasics

# Apply migrations
dotnet ef database update --project LearnAPIBasics
```

### Configuration

Edit `appsettings.json` to configure:
- Connection strings
- Logging levels
- Rate limiting (in middleware code)

## 📚 Additional Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [RESTful Web APIs Book](https://www.oreilly.com/library/view/restful-web-apis/9781449359708/)
- [FluentValidation Documentation](https://docs.fluentvalidation.net/)
- [Entity Framework Core Documentation](https://docs.microsoft.com/en-us/ef/core/)

## 🤝 Contributing

This is a learning project. Feel free to:
- Experiment with the code
- Add new features
- Modify existing implementations
- Learn by doing!

## 📝 License

This project is for educational purposes. Use it freely to learn about ASP.NET Core Web APIs.

## 🎯 Next Steps

After mastering this project, consider learning:

1. **Authentication & Authorization**
   - JWT tokens
   - OAuth 2.0
   - Role-based access control

2. **Advanced Patterns**
   - CQRS (Command Query Responsibility Segregation)
   - MediatR
   - AutoMapper

3. **Testing**
   - Unit tests
   - Integration tests
   - API testing strategies

4. **Performance**
   - Response compression
   - Output caching
   - Database query optimization

5. **Deployment**
   - Docker containerization
   - CI/CD pipelines
   - Cloud deployment (Azure, AWS, etc.)

---


