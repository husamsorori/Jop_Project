using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Job_api.Models;
using Job_api.Service;
using Job_api.Data;

namespace Job_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchersController : ControllerBase
    {
        private readonly MYcontext _context;
        private readonly ITokenCreate _tokenCreate;

        public SearchersController(MYcontext context, ITokenCreate tokenCreate)
        {
            _context = context;
            _tokenCreate = tokenCreate;
        }

        // GET: api/Searchers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Searcher>>> GetSearchers()
        {
            return await _context.Searchers.ToListAsync();
        }

        // GET: api/Searchers/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Searcher>> GetSearcher(int id)
        {
            var searcher = await _context.Searchers.FindAsync(id);

            if (searcher == null)
            {
                return NotFound();
            }

            return searcher;
        }

        // PUT: api/Searchers/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSearcher(int id, Searcher searcher)
        {
            if (id != searcher.Id)
            {
                return BadRequest();
            }

            _context.Entry(searcher).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SearcherExists(id))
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


        // GET: api/Searchers/5/Image
        [HttpGet("Image/{id}")]
        public async Task<IActionResult> GetSearcherImage(int id)
        {
            var searcher = await _context.Searchers.FindAsync(id);

            if (searcher == null || string.IsNullOrEmpty(searcher.Img))
            {
                return NotFound();
            }

            return Ok(new { imageUrl = searcher.Img });
        } 
        [HttpGet("CompanyImage/{id}")]
        public async Task<IActionResult> GetCompaniesImage(int id)
        {
            var Company = await _context.companies.FindAsync(id);

            if (Company == null || string.IsNullOrEmpty(Company.Img))
            {
                return NotFound();
            }

            return Ok(new { imageUrl = Company.Img });
        }
        // POST: api/Searchers
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Searcher>> PostSearcher(Searcher searcher)
        {
            _context.Searchers.Add(searcher);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetSearcher", new { id = searcher.Id }, searcher);
        }

        // DELETE: api/Searchers/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSearcher(int id)
        {
            var searcher = await _context.Searchers.FindAsync(id);
            if (searcher == null)
            {
                return NotFound();
            }

            _context.Searchers.Remove(searcher);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        [HttpPost("Userlogin")]
        public async Task<IActionResult> Userlogin([FromBody] Userlogin userlogin)
        {
            if (string.IsNullOrEmpty(userlogin.Email) || string.IsNullOrEmpty(userlogin.Password))
            {
                return BadRequest(new { Message = "يجب إدخال البريد الإلكتروني وكلمة المرور." });
            }

            object userlog = null; // تعريف كائن عام للتحقق من الجدولين
            string userType = "Searchers"; // افتراضيًا يكون المستخدم User
            int id = 0;

            // البحث في جدول المستخدمين العاديين
            var user = await _context.Searchers.SingleOrDefaultAsync(u => u.Email == userlogin.Email && u.Pass == userlogin.Password);
            if (user != null)
            {
                userlog = user;
                userType = "Searchers";
                id = user.Id;
            }
            else
            {
                // البحث في جدول الشركات
                var company = await _context.companies.SingleOrDefaultAsync(c => c.Email == userlogin.Email && c.Pass == userlogin.Password);
                if (company != null)
                {
                    userlog = company;
                    userType = "Admin";
                    id = company.Id;
                }
            }

            // إذا لم يتم العثور على المستخدم في أي جدول
            if (userlog == null)
            {
                return Unauthorized(new { Message = "البريد الإلكتروني أو كلمة المرور غير صحيحة." });
            }

            // إنشاء التوكن بناءً على البريد الإلكتروني ونوع المستخدم
            var token = _tokenCreate.GetToken(userlogin.Email, userType);

            return Ok(new
            {
                State = "تم تسجيل الدخول بنجاح",
                Token = token,
                UserType = userType,// إرجاع نوع المستخدم مع الاستجابة
                Id = id
            });
        }

        private bool SearcherExists(int id)
        {
            return _context.Searchers.Any(e => e.Id == id);
        }
    }
}
