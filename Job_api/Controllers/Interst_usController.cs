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
    public class Interst_usController : ControllerBase
    {
        private readonly MYcontext _context;

        public Interst_usController(MYcontext context)
        {
            _context = context;
        }

        // GET: api/Interst_us
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Interst_us>>> GetInterst_us()
        {
            return await _context.Interst_us.ToListAsync();
        }


        // GET: api/Interst_us/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Interst_us>> GetInterst_us(int id)
        {
            var interst_us = await _context.Interst_us.FindAsync(id);

            if (interst_us == null)
            {
                return NotFound();
            }

            return interst_us;
        }

        // PUT: api/Interst_us/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutInterst_us(int id, Interst_us interst_us)
        {
            if (id != interst_us.Id)
            {
                return BadRequest();
            }

            _context.Entry(interst_us).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Interst_usExists(id))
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

        // POST: api/Interst_us
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Interst_us>> PostInterst_us(Interst_us interst_us)
        {
            _context.Interst_us.Add(interst_us);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetInterst_us", new { id = interst_us.Id }, interst_us);
        }

        // DELETE: api/Interst_us/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInterst_us(int id)
        {
            var interst_us = await _context.Interst_us.FindAsync(id);
            if (interst_us == null)
            {
                return NotFound();
            }

            _context.Interst_us.Remove(interst_us);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool Interst_usExists(int id)
        {
            return _context.Interst_us.Any(e => e.Id == id);
        }
    }
}
