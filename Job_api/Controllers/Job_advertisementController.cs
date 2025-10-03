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
    public class Job_advertisementController : ControllerBase
    {
        private readonly MYcontext _context;

        public Job_advertisementController(MYcontext context)
        {
            _context = context;
        }

        // GET: api/Job_advertisement
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Job_advertisement>>> GetJob_advertisements()
        {
            return await _context.Job_advertisements.ToListAsync();
        }

        // GET: api/Job_advertisement/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Job_advertisement>> GetJob_advertisement(int id)
        {
            var job_advertisement = await _context.Job_advertisements.FindAsync(id);

            if (job_advertisement == null)
            {
                return NotFound();
            }

            return job_advertisement;
        }

        // PUT: api/Job_advertisement/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutJob_advertisement(int id, Job_advertisement job_advertisement)
        {
            if (id != job_advertisement.Id)
            {
                return BadRequest();
            }

            _context.Entry(job_advertisement).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Job_advertisementExists(id))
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

        // POST: api/Job_advertisement
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Job_advertisement>> PostJob_advertisement(Job_advertisement job_advertisement)
        {
            _context.Job_advertisements.Add(job_advertisement);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetJob_advertisement", new { id = job_advertisement.Id }, job_advertisement);
        }

        // DELETE: api/Job_advertisement/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJob_advertisement(int id)
        {
            var job_advertisement = await _context.Job_advertisements.FindAsync(id);
            if (job_advertisement == null)
            {
                return NotFound();
            }

            _context.Job_advertisements.Remove(job_advertisement);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool Job_advertisementExists(int id)
        {
            return _context.Job_advertisements.Any(e => e.Id == id);
        }
    }
}
