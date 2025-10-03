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
    public class Expier_usController : ControllerBase
    {
        private readonly MYcontext _context;

        public Expier_usController(MYcontext context)
        {
            _context = context;
        }

        // GET: api/Expier_us
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Expier_us>>> GetExpier_us()
        {
            return await _context.Expier_us.ToListAsync();
        }

        // GET: api/Expier_us/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Expier_us>> GetExpier_us(int id)
        {
            var expier_us = await _context.Expier_us.FindAsync(id);

            if (expier_us == null)
            {
                return NotFound();
            }

            return expier_us;
        }

        // PUT: api/Expier_us/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutExpier_us(int id, Expier_us expier_us)
        {
            if (id != expier_us.Id)
            {
                return BadRequest();
            }

            _context.Entry(expier_us).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Expier_usExists(id))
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

        // POST: api/Expier_us
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Expier_us>> PostExpier_us(Expier_us expier_us)
        {
            _context.Expier_us.Add(expier_us);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetExpier_us", new { id = expier_us.Id }, expier_us);
        }

        // DELETE: api/Expier_us/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteExpier_us(int id)
        {
            var expier_us = await _context.Expier_us.FindAsync(id);
            if (expier_us == null)
            {
                return NotFound();
            }

            _context.Expier_us.Remove(expier_us);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool Expier_usExists(int id)
        {
            return _context.Expier_us.Any(e => e.Id == id);
        }
    }
}
