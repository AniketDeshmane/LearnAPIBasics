using FluentValidation;
using FluentValidation.AspNetCore;
using LearnAPIBasics.Data;
using LearnAPIBasics.Filters;
using LearnAPIBasics.Middleware;
using LearnAPIBasics.MinimalApis;
using LearnAPIBasics.Services;
using LearnAPIBasics.Validators;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();

// Configure API versioning
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new HeaderApiVersionReader("X-API-Version")
    );
});

builder.Services.AddVersionedApiExplorer(setup =>
{
    setup.GroupNameFormat = "'v'VVV";
    setup.SubstituteApiVersionInUrl = true;
});

// Add Entity Framework Core with SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=books.db"));

// Register services
// Use InMemoryBookService for basic examples
builder.Services.AddSingleton<IBookService, InMemoryBookService>();

// Uncomment to use EF Core service instead:
// builder.Services.AddScoped<IBookService, EfBookService>();

// To use cached service, you would need to manually wrap it:
// builder.Services.AddSingleton<IBookService>(sp => 
//     new CachedBookService(
//         new InMemoryBookService(), 
//         sp.GetRequiredService<IMemoryCache>(),
//         sp.GetRequiredService<ILogger<CachedBookService>>()));

// Add memory cache for caching service
builder.Services.AddMemoryCache();

// Add FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<CreateBookDtoValidator>();

// Add validation filter
builder.Services.AddScoped<ValidationFilter>();

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() 
    { 
        Version = "v1", 
        Title = "Learn API Basics - API Documentation",
        Description = "A comprehensive learning resource for ASP.NET Core Web APIs covering basic to advanced concepts."
    });
    
    c.SwaggerDoc("v2", new() 
    { 
        Version = "v2", 
        Title = "Learn API Basics - API Documentation v2",
        Description = "Version 2 of the API with enhanced features including HATEOAS links."
    });

    // Configure versioning in Swagger
    c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Configure the HTTP request pipeline

// Global exception handling middleware (should be early in pipeline)
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Rate limiting middleware
app.UseMiddleware<RateLimitingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "API v1");
        options.SwaggerEndpoint("/swagger/v2/swagger.json", "API v2");
        options.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
    });
}

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthorization();

// Map controllers
app.MapControllers();

// Map minimal API endpoints
app.MapBasicEndpoints();

// Ensure database is created (for EF Core)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}

app.Run();
