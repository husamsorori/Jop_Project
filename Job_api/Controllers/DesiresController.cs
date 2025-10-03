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
    public class DesiresController : ControllerBase
    {
        private readonly MYcontext _context;

        public DesiresController(MYcontext context)
        {
            _context = context;
        }

        // GET: api/Desires
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Desire>>> GetDesires()
        {
            return await _context.Desires.ToListAsync();
        }

        // GET: api/Desires/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Desire>> GetDesire(int id)
        {
            var desire = await _context.Desires.FindAsync(id);

            if (desire == null)
            {
                return NotFound();
            }

            return desire;
        }

        // PUT: api/Desires/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutDesire(int id, Desire desire)
        {
            if (id != desire.Id)
            {
                return BadRequest();
            }

            _context.Entry(desire).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!DesireExists(id))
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

        // POST: api/Desires
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Desire>> PostDesire(Desire desire)
        {
            _context.Desires.Add(desire);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetDesire", new { id = desire.Id }, desire);
        }

        // DELETE: api/Desires/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDesire(int id)
        {
            var desire = await _context.Desires.FindAsync(id);
            if (desire == null)
            {
                return NotFound();
            }

            _context.Desires.Remove(desire);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool DesireExists(int id)
        {
            return _context.Desires.Any(e => e.Id == id);
        }
    }
}
