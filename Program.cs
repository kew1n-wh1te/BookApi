using Microsoft.EntityFrameworkCore;
using BookApi.Data;
using BookApi.Models;
using BookApi.Services;

var builder = WebApplication.CreateBuilder(args);

var connectionString =
    builder.Configuration.GetConnectionString("LibraryConnection");

builder.Services.AddDbContext<LibraryDbContext>(options =>
{
    options.UseSqlite(connectionString);
});

builder.Services.AddScoped<IBookService, BookService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider
        .GetRequiredService<LibraryDbContext>();

    db.Database.EnsureCreated();

    if (!db.Books.Any())
    {
        db.Books.AddRange(
            new Book
            {
                Title = "Clean Code",
                Author = "Robert Martin",
                Year = 2008,
                Rating = 4.8
            },

            new Book
            {
                Title = "The Pragmatic Programmer",
                Author = "Andrew Hunt",
                Year = 1999,
                Rating = 4.7
            },

            new Book
            {
                Title = "Design Patterns",
                Author = "Erich Gamma",
                Year = 1994,
                Rating = 4.6
            }
        );

        db.SaveChanges();
    }
}

app.MapGet("/", () =>
{
    return "Library API is running";
});

app.MapGet("/api/books", async (
    LibraryDbContext db,
    IBookService service,
    IConfiguration configuration) =>
{
    var maxBooks =
        configuration.GetValue<int>("LibrarySettings:MaxBooks");

    var version =
        configuration["LibrarySettings:ApiVersion"];

    var books = await db.Books
        .Take(maxBooks)
        .ToListAsync();

    var result = service.PrepareBooks(books);

    return Results.Ok(new
    {
        version,
        books = result
    });
});

app.MapGet("/api/settings", (
    IConfiguration configuration) =>
{
    return Results.Ok(new
    {
        libraryName =
            configuration["LibrarySettings:LibraryName"],

        apiVersion =
            configuration["LibrarySettings:ApiVersion"],

        maxBooks =
            configuration.GetValue<int>("LibrarySettings:MaxBooks")
    });
});

app.Run();