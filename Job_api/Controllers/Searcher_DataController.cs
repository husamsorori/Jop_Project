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
    public class Searcher_DataController : ControllerBase
    {
        private readonly MYcontext _context;

        public Searcher_DataController(MYcontext context)
        {
            _context = context;
        }

        // GET: api/Searcher_Data
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Searcher_Data>>> GetSearcher_Datas()
        {
            return await _context.Searcher_Datas.ToListAsync();
        }

        // GET: api/Searcher_Data/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Searcher_Data>> GetSearcher_Data(int id)
        {
            var searcher_Data = await _context.Searcher_Datas.FindAsync(id);

            if (searcher_Data == null)
            {
                return NotFound();
            }

            return searcher_Data;
        }

        // PUT: api/Searcher_Data/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSearcher_Data(int id, Searcher_Data searcher_Data)
        {
            if (id != searcher_Data.Id)
            {
                return BadRequest();
            }

            _context.Entry(searcher_Data).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!Searcher_DataExists(id))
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

        // POST: api/Searcher_Data
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Searcher_Data>> PostSearcher_Data(Searcher_Data searcher_Data)
        {
            _context.Searcher_Datas.Add(searcher_Data);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetSearcher_Data", new { id = searcher_Data.Id }, searcher_Data);
        }

        // DELETE: api/Searcher_Data/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSearcher_Data(int id)
        {
            var searcher_Data = await _context.Searcher_Datas.FindAsync(id);
            if (searcher_Data == null)
            {
                return NotFound();
            }

            _context.Searcher_Datas.Remove(searcher_Data);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool Searcher_DataExists(int id)
        {
            return _context.Searcher_Datas.Any(e => e.Id == id);
        }
    }
}
