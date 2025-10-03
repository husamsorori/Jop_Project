using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Job_api.Models;
using Job_api.Data;

namespace Job_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class interestsController : ControllerBase
    {
        private readonly MYcontext _context;

        public interestsController(MYcontext context)
        {
            _context = context;
        }

        // GET: api/interests
        [HttpGet]
        public async Task<ActionResult<IEnumerable<interest>>> Getinterest()
        {
            return await _context.interest.ToListAsync();
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserSkills(int userId)
        {
            var skills = await _context.Interst_us
                .Where(s => s.SearcherId == userId)
                .Include(s => s.interest)
                .Select(s => s.interest) // تحديد المهارات فقط
                .ToListAsync();

            return Ok(skills);
        }
        // GET: api/interests/5
        [HttpGet("{id}")]
        public async Task<ActionResult<interest>> Getinterest(int id)
        {
            var interest = await _context.interest.FindAsync(id);

            if (interest == null)
            {
                return NotFound();
            }

            return interest;
        }

        // PUT: api/interests/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> Putinterest(int id, interest interest)
        {
            if (id != interest.Id)
            {
                return BadRequest();
            }

            _context.Entry(interest).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!interestExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/interests
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<interest>> Postinterest(interest interest)
        {
            _context.interest.Add(interest);
            await _context.SaveChangesAsync();

            return CreatedAtAction("Getinterest", new { id = interest.Id }, interest);
        }

        // DELETE: api/interests/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deleteinterest(int id)
        {
            var interest = await _context.interest.FindAsync(id);
            if (interest == null)
            {
                return NotFound();
            }

            _context.interest.Remove(interest);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool interestExists(int id)
        {
            return _context.interest.Any(e => e.Id == id);
        }
    }
}
