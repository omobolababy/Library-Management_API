using LibraryManagement_API.Model;
using LibraryManagement_API.Responses;

namespace LibraryManagement_API.Interface;

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetAllBooks();

    Task<Book> GetBookById(int id);

    Task<object> CreateBook(CreateBookDto createBookDto);

    Task<object> UpdateBook(int id, Book book);

    Task<object> DeleteBook(int id);

    Task<IEnumerable<Book>> SearchBooks(string title);

    Task<IEnumerable<Book>> GetBooksByCategory(string category);

    Task<IEnumerable<Book>> GetOutOfStockBooks();
}