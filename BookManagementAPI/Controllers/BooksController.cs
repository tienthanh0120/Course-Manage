using BookManagementAPI.Data;
using BookManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace BookManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ODataController
    {
        private readonly InMemoryDataStore _dataStore;

        public BooksController(InMemoryDataStore dataStore)
        {
            _dataStore = dataStore;
        }

        // GET: api/books - With OData support
        [HttpGet]
        [EnableQuery]
        public ActionResult<IQueryable<Book>> GetBooks()
        {
            return Ok(_dataStore.Books.AsQueryable());
        }

        // GET: api/books/5
        [HttpGet("{id}")]
        public ActionResult<Book> GetBook(int id)
        {
            var book = _dataStore.Books.FirstOrDefault(b => b.BookId == id);
            
            if (book == null)
            {
                return NotFound();
            }
            
            return Ok(book);
        }

        // GET: api/books/author/5 - Get all books by a specific author
        [HttpGet("author/{id}")]
        public ActionResult<IEnumerable<Book>> GetBooksByAuthor(int id)
        {
            var author = _dataStore.Authors.FirstOrDefault(a => a.AuthorId == id);
            
            if (author == null)
            {
                return NotFound(new { message = $"Author with ID {id} not found" });
            }

            var bookIds = _dataStore.BookAuthors
                .Where(ba => ba.AuthorId == id)
                .Select(ba => ba.BookId)
                .ToList();

            var books = _dataStore.Books
                .Where(b => bookIds.Contains(b.BookId))
                .ToList();

            return Ok(books);
        }

        // POST: api/books
        [HttpPost]
        public ActionResult<Book> CreateBook([FromBody] Book book)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Validate CategoryId
            var categoryExists = _dataStore.Categories
                .Any(c => c.CategoryId == book.CategoryId);
            
            if (!categoryExists)
            {
                return BadRequest(new { message = "Invalid CategoryId" });
            }

            // Generate new ID
            book.BookId = _dataStore.GetNextBookId();
            
            // Add to data store
            _dataStore.Books.Add(book);

            return CreatedAtAction(nameof(GetBook), new { id = book.BookId }, book);
        }

        
    }
}
