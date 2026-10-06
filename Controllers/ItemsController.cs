using BuffetRental.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuffetRental.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ItemsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ItemsController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(new { message = "Waiting for database models." });
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(new { message = $"Fetching item {id}" });
        }

        [HttpPost]
        public IActionResult Create()
        {
            return StatusCode(501, new { message = "Waiting for database models." });
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id)
        {
            return StatusCode(501, new { message = "Waiting for database models." });
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            return StatusCode(501, new { message = "Waiting for database models." });
        }
    }
}
