using LibraryManagement_API.Data;
using LibraryManagement_API.Interface;
using LibraryManagement_API.Model;
using LibraryManagement_API.Responses;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement_API.Services;

public class BookRepository : IBookRepository
{
    private readonly ApplicationDbContext _dbcontext;

    public BookRepository(ApplicationDbContext dbcontext)
    {
        _dbcontext = dbcontext;
    }
    public async Task<IEnumerable<Book>> GetAllBooks()
    {
        var books =  await _dbcontext.Books.ToListAsync();
        return books;
    }

    public async Task<Book> GetBookById(int id)
    {
        var books =  await _dbcontext.Books.FirstOrDefaultAsync(x => x.Id == id);
        if (books == null)
        {
            throw new Exception("Book not found");
        }
        
        return books;
    }

    public async Task<object> CreateBook(CreateBookDto book)
    {
        var Book = await _dbcontext.Books.FirstOrDefaultAsync(x => x.Title == book.Title);
        if (Book != null)
        {
            throw new Exception("Book already exist");
        }
        if (book.Quantity < 0)
            throw new Exception("Quantity cannot be negative");

        if (book.Price <= 0)
            throw new Exception("Price must be greater than zero");

        Book = new Book
        {
            Id = Random.Shared.Next(100, 999),
            Title = book.Title,
            Author = book.Author,
            Category = book.Category,
            Price = book.Price,
            Quantity = book.Quantity,
            CreatedAt = DateTime.Now
        };

        await _dbcontext.Books.AddAsync(Book);
        await _dbcontext.SaveChangesAsync();
        return Book;
    }
    

    public async Task<object> UpdateBook(int id, Book book)
    {
        var existingBook = await _dbcontext.Books.FindAsync(id);

        if (existingBook == null)
            return null;

        if (book.Quantity < 0)
            throw new Exception("Quantity cannot be negative");

        if (book.Price <= 0)
            throw new Exception("Price must be greater than zero");

        existingBook.Title = book.Title;
        existingBook.Author = book.Author;
        existingBook.Category = book.Category;
        existingBook.Price = book.Price;
        existingBook.Quantity = book.Quantity;

        await _dbcontext.SaveChangesAsync();

        return existingBook;
    }

    public async Task<object> DeleteBook(int id)
    {
         var book = await _dbcontext.Books.FindAsync(id);
        
                    if (book == null)
                        return false;
        
                    _dbcontext.Books.Remove(book);
        
                    await _dbcontext.SaveChangesAsync();
        
                    return true;
    }

    public async Task<IEnumerable<Book>> SearchBooks(string title)
    {
        return await _dbcontext.Books .Where(b => b.Title.ToLower().Contains(title.ToLower())) .ToListAsync();
    }

    public async Task<IEnumerable<Book>> GetBooksByCategory(string category)
    {
        return await _dbcontext.Books.Where(b => b.Category.ToLower().Equals(category.ToLower())).ToListAsync();
    }

    public async Task<IEnumerable<Book>> GetOutOfStockBooks()
    {
        return await _dbcontext.Books .Where(b => b.Quantity == 0) .ToListAsync();
    }
}