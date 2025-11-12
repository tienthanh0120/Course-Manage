using BookManagementAPI.Data;
using BookManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly InMemoryDataStore _dataStore;

        public CategoriesController(InMemoryDataStore dataStore)
        {
            _dataStore = dataStore;
        }

        // GET: api/categories
        [HttpGet]
        public ActionResult<IEnumerable<Category>> GetCategories()
        {
            return Ok(_dataStore.Categories);
        }

        // GET: api/categories/5
        [HttpGet("{id}")]
        public ActionResult<Category> GetCategory(int id)
        {
            var category = _dataStore.Categories.FirstOrDefault(c => c.CategoryId == id);
            
            if (category == null)
            {
                return NotFound();
            }
            
            return Ok(category);
        }
    }
}
