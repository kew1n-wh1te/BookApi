using BookApi.Models;

namespace BookApi.Services;

public class BookService : IBookService
{
    public IEnumerable<object> PrepareBooks(IEnumerable<Book> books)
    {
        return books
            .OrderByDescending(book => book.Rating)
            .Select(book => new
            {
                book.Id,
                book.Title,
                book.Author,
                book.Year,
                book.Rating,
                Recommended = book.Rating >= 4.5
            });
    }
}