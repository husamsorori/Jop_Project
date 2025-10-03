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
    public class Works_FileController : ControllerBase
    {
        private readonly MYcontext _context;

        public Works_FileController(MYcontext context)
        {
            _context = context;
        }

        // GET: api/Works_File
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Works_File>>> GetWorks_Files()
        {
            return await _context.Works_Files.ToListAsync();
        }

        // GET: api/Works_File/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Works_File>> GetWorks_File(int id)
        {
            var works_File = await _context.Works_Files.FindAsync(id);

            if (works_File == null)
            {
                return NotFound();
            }

            return works_File;
        }

        // PUT: api/Works_File/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutWorks_File(int id, Works_File works_File)
        {
            if (id != works_File.Id)
            {
                return BadRequest();
            }

            _context.Entry(works_File).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Works_FileExists(id))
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

        // POST: api/Works_File
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Works_File>> PostWorks_File(Works_File works_File)
        {
            _context.Works_Files.Add(works_File);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetWorks_File", new { id = works_File.Id }, works_File);
        }

        // DELETE: api/Works_File/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteWorks_File(int id)
        {
            var works_File = await _context.Works_Files.FindAsync(id);
            if (works_File == null)
            {
                return NotFound();
            }

            _context.Works_Files.Remove(works_File);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool Works_FileExists(int id)
        {
            return _context.Works_Files.Any(e => e.Id == id);
        }
    }
}
