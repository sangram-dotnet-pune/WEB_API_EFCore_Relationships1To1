using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WEB_API_EFCore_Relationships1To1.Models;

namespace WEB_API_EFCore_Relationships1To1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PersonController(AppDbContext context) { _context = context; }

        [HttpPost("Create-person")]

        public async Task<IActionResult> Create([FromBody] Person person)
        {
            if (person == null) { return BadRequest(); }

            _context.Persons.Add(person);
            _context.SaveChanges();
            return Ok(person);
        }
    }
}
