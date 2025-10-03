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
    public class UsersController : ControllerBase
    {
        private readonly MYcontext _context;
        private readonly ITokenCreate _tokenCreate;

        public UsersController(MYcontext context , ITokenCreate tokenCreate)
        {
            _context = context;
            _tokenCreate = tokenCreate;
        }

        // GET: api/Users
        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetUsers()
        {
            return await _context.Users.ToListAsync();
        }

        // GET: api/Users/5
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUser(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            return user;
        }

        // PUT: api/Users/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUser(int id, User user)
        {
            if (id != user.Id)
            {
                return BadRequest();
            }

            _context.Entry(user).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UserExists(id))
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

        // POST: api/Users
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<User>> PostUser(User user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetUser", new { id = user.Id }, user);
        }

        // DELETE: api/Users/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            _context.Users.Remove(user);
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
                UserType = userType ,// إرجاع نوع المستخدم مع الاستجابة
                Id =id
            });
        }

        //public async Task<IActionResult> Userlogin([FromBody] Userlogin userlogin)
        //{
        //    if (string.IsNullOrEmpty(userlogin.Email) || string.IsNullOrEmpty(userlogin.Password))
        //    {
        //        return BadRequest();
        //    }
        //    var userlog = await _context.Users.SingleOrDefaultAsync(u => u.Email == userlogin.Email && u.Password == userlogin.Password);
        //    if (userlog == null)
        //    {
        //        return Unauthorized();
        //    }

        //    var token = _tokenCreate.GetToken(userlogin.Email);
        //    return Ok(new
        //    {
        //        State = "تم تسجيل الدخول",
        //        Token = token,

        //    });

        //}

        private bool UserExists(int id)
        {
            return _context.Users.Any(e => e.Id == id);
        }
    }
}
