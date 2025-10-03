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
    public class Skai_usController : ControllerBase
    {
        private readonly MYcontext _context;

        public Skai_usController(MYcontext context)
        {
            _context = context;
        }

        // GET: api/Skai_us
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Skai_us>>> GetSkai_us()
        {
            return await _context.Skai_us.ToListAsync();
        }

        // GET: api/Skai_us/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Skai_us>> GetSkai_us(int id)
        {
            var skai_us = await _context.Skai_us.FindAsync(id);

            if (skai_us == null)
            {
                return NotFound();
            }

            return skai_us;
        }

        // PUT: api/Skai_us/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSkai_us(int id, Skai_us skai_us)
        {
            if (id != skai_us.Id)
            {
                return BadRequest();
            }

            _context.Entry(skai_us).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Skai_usExists(id))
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

        // POST: api/Skai_us
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Skai_us>> PostSkai_us(Skai_us skai_us)
        {
            _context.Skai_us.Add(skai_us);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetSkai_us", new { id = skai_us.Id }, skai_us);
        }

        // DELETE: api/Skai_us/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSkai_us(int id)
        {
            var skai_us = await _context.Skai_us.FindAsync(id);
            if (skai_us == null)
            {
                return NotFound();
            }

            _context.Skai_us.Remove(skai_us);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool Skai_usExists(int id)
        {
            return _context.Skai_us.Any(e => e.Id == id);
        }
    }
}
