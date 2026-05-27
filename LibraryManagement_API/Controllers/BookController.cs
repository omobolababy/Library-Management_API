using LibraryManagement_API.Interface;
using LibraryManagement_API.Model;
using LibraryManagement_API.Responses;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement_API.Controllers;
[ApiController]
[Route("api/[controller]")]

public class BookController : ControllerBase
{
 private readonly IBookRepository _repository;

 public BookController(IBookRepository repository)
 {
  _repository = repository;
 }

 [HttpGet("Get-All-Books")]
 public async Task<IActionResult> GetAllBooks()
 {
  var  books = await _repository.GetAllBooks();
  return Ok(books);
 }

 [HttpGet("{id}")]
 public async Task<IActionResult> GetBookById(int id)
 {
  var book = await _repository.GetBookById(id);

  if (book == null)
   return NotFound("Book not found");

  return Ok(book);
 }
 
 [HttpPost]
 public async Task<IActionResult> CreateBook(CreateBookDto createbookdto)
 {
  var createdBook = await _repository.CreateBook(createbookdto);

  return Ok(createdBook);
 }

 [HttpPut("{id}")]
 public async Task<IActionResult> UpdateBook(int id, Book book)
 {
  var updatedBook = await _repository.UpdateBook(id, book);

  if (updatedBook == null)
   return NotFound("Book not found");

  return Ok(updatedBook);
 }
 
 [HttpDelete("{id}")]
 public async Task<IActionResult> DeleteBook(int id)
 {
  var studentdeleted = await _repository.DeleteBook(id);
  return Ok(studentdeleted);
 }

 [HttpGet("search")]
 public async Task<IActionResult> SearchBooks(string title)
 {
  return Ok(await _repository.SearchBooks(title));
 }

 [HttpGet("category")]
 public async Task<IActionResult> GetBooksByCategory(string category)
 {
  return Ok(await _repository.GetBooksByCategory(category));
 }

 [HttpGet("outofstock")]
 public async Task<IActionResult> GetOutOfStockBooks()
 {
  return Ok(await _repository.GetOutOfStockBooks());
 }
}
