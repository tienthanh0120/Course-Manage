using BookManagementAPI.Data;
using BookManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;

namespace BookManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthorsController : ODataController
    {
        private readonly InMemoryDataStore _dataStore;

        public AuthorsController(InMemoryDataStore dataStore)
        {
            _dataStore = dataStore;
        }

        // GET: api/authors - With OData support
        [HttpGet]
        [EnableQuery]
        public ActionResult<IQueryable<Author>> GetAuthors()
        {
            return Ok(_dataStore.Authors.AsQueryable());
        }

        // GET: api/authors/5
        [HttpGet("{id}")]
        public ActionResult<Author> GetAuthor(int id)
        {
            var author = _dataStore.Authors.FirstOrDefault(a => a.AuthorId == id);
            
            if (author == null)
            {
                return NotFound();
            }
            
            return Ok(author);
        }

        // GET: api/authors/book/5 - Get all authors of a specific book
        [HttpGet("book/{id}")]
        public ActionResult<IEnumerable<Author>> GetAuthorsByBook(int id)
        {
            var book = _dataStore.Books.FirstOrDefault(b => b.BookId == id);
            
            if (book == null)
            {
                return NotFound(new { message = $"Book with ID {id} not found" });
            }

            var authorIds = _dataStore.BookAuthors
                .Where(ba => ba.BookId == id)
                .Select(ba => ba.AuthorId)
                .ToList();

            var authors = _dataStore.Authors
                .Where(a => authorIds.Contains(a.AuthorId))
                .ToList();

            return Ok(authors);
        }

        // POST: api/authors
        [HttpPost]
        public ActionResult<Author> CreateAuthor([FromBody] Author author)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            // Generate new ID
            author.AuthorId = _dataStore.GetNextAuthorId();
            
            // Add to data store
            _dataStore.Authors.Add(author);

            return CreatedAtAction(nameof(GetAuthor), new { id = author.AuthorId }, author);
        }

    }
}
