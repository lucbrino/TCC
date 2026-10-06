using BuffetRental.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuffetRental.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class InvoicesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InvoicesController(AppDbContext context)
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
            return Ok(new { message = $"Fetching invoice {id}" });
        }

        [HttpPost("generate/{quoteId}")]
        public IActionResult GenerateInvoice(int quoteId)
        {
            return StatusCode(501, new { message = "Waiting for database models." });
        }

        [HttpPatch("{id}/cancel")]
        public IActionResult Cancel(int id)
        {
            return StatusCode(501, new { message = "Waiting for database models." });
        }
    }
}
