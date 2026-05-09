using BookApi.Models;

namespace BookApi.Services;

public interface IBookService
{
    IEnumerable<object> PrepareBooks(IEnumerable<Book> books);
}