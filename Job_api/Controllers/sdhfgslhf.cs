using Job_api.Data;
using Job_api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Job_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class sdhfgslhf : ControllerBase
    {
        private readonly MYcontext _context;
        public sdhfgslhf(MYcontext context )
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Country>>> hhhhhhhhhh()
        {
            return await _context.Country.ToListAsync();
        }
    }
}
