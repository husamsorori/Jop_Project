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
    public class SkilsController : ControllerBase
    {
        private readonly MYcontext _context;

        public SkilsController(MYcontext context)
        {
            _context = context;
        }

        // GET: api/Skils
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Skil>>> GetSkils()
        {
            return await _context.Skils.ToListAsync();
        }

        // GET: api/Skils/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Skil>> GetSkil(int id)
        {
            var skil = await _context.Skils.FindAsync(id);

            if (skil == null)
            {
                return NotFound();
            }

            return skil;
        }



        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserSkills(int userId)
        {
            var skills = await _context.Skai_us
                .Where(s => s.SearcherId == userId)
                .Include(s => s.Skil)
                .Select(s => s.Skil) // تحديد المهارات فقط
                .ToListAsync();

            return Ok(skills);
        }

        // PUT: api/Skils/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSkil(int id, Skil skil)
        {
            if (id != skil.Id)
            {
                return BadRequest();
            }

            _context.Entry(skil).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SkilExists(id))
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

        // POST: api/Skils
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Skil>> PostSkil(Skil skil)
        {
            _context.Skils.Add(skil);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetSkil", new { id = skil.Id }, skil);
        }

        // DELETE: api/Skils/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSkil(int id)
        {
            var skil = await _context.Skils.FindAsync(id);
            if (skil == null)
            {
                return NotFound();
            }

            _context.Skils.Remove(skil);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool SkilExists(int id)
        {
            return _context.Skils.Any(e => e.Id == id);
        }
    }
}
