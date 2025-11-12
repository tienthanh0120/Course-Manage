using BookManagementAPI.Data;
using BookManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NationalitiesController : ControllerBase
    {
        private readonly InMemoryDataStore _dataStore;

        public NationalitiesController(InMemoryDataStore dataStore)
        {
            _dataStore = dataStore;
        }

        // GET: api/nationalities
        [HttpGet]
        public ActionResult<IEnumerable<Nationality>> GetNationalities()
        {
            return Ok(_dataStore.Nationalities);
        }

        // GET: api/nationalities/5
        [HttpGet("{id}")]
        public ActionResult<Nationality> GetNationality(int id)
        {
            var nationality = _dataStore.Nationalities.FirstOrDefault(n => n.NationalityId == id);
            
            if (nationality == null)
            {
                return NotFound();
            }
            
            return Ok(nationality);
        }
    }
}
