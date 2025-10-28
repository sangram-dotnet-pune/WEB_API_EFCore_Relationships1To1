using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WEB_API_EFCore_Relationships1To1.Models;

namespace WEB_API_EFCore_Relationships1To1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PassportController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PassportController(AppDbContext context) { _context = context; }

        [HttpPost("Create-passport")]

        public async Task<IActionResult> Create([FromBody] Passport passport)
        {
            if (passport == null) { return BadRequest(); }

           await _context.Passports.AddAsync(passport);
            _context.SaveChanges();
            return Ok(passport);
        }


        [HttpGet("Get-person-and-passport{id}")]
        public async Task<IActionResult> GetPersonWithPassport(int id)
        {
            var person = await _context.Persons
     .Include(p => p.Passport)  // Optional: load related Passport
     .FirstOrDefaultAsync(p => p.PersonId == id);

            if (person == null) return NotFound("Person Not Found");

            return Ok(person);

        }
    }
}
