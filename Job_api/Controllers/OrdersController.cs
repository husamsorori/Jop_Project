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
    public class OrdersController : ControllerBase
    {
        private readonly MYcontext _context;

        public OrdersController(MYcontext context)
        {
            _context = context;
        }

        // GET: api/Orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders()
        {
            return await _context.Orders.ToListAsync();
        }
        // في الـ API
        [HttpGet("GetOrdersByCompany/{companyId}")]
        public async Task<IActionResult> GetOrdersByCompany(int companyId)
        {
            try
            {
                // جلب المتقدمين الذين تقدموا على الوظائف الخاصة بالشركة
                var orders = await _context.Orders
                    .Include(o => o.Job_advertisement) // تحميل الوظيفة المرتبطة
                    .Where(o => o.Job_advertisement.CompanyId == companyId) // التصفية بناءً على CompanyId
                    .Select(o => new
                    {
                        o.Id,
                        o.Recept_data,
                        o.Present_data,
                        o.Number_Present,
                        o.Statuse,
                        o.Accept,
                        o.Un_Accept,
                        o.Time,
                        o.Job_advertisementId,
                        o.SearcherId,
                        //Job_advertisement = new
                        //{
                        //    o.Job_advertisement.Id,
                        //    o.Job_advertisement.Name_job,
                        //    o.Job_advertisement.CompanyId
                        //}
                    })
                    .ToListAsync();

                return Ok(orders);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "حدث خطأ أثناء جلب البيانات: " + ex.Message);
            }
        }
        // GET: api/Orders/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            return order;
        }

        // PUT: api/Orders/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOrder(int id, Order order)
        {
            if (id != order.Id)
            {
                return BadRequest();
            }

            _context.Entry(order).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OrderExists(id))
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

        // POST: api/Orders
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Order>> PostOrder(Order order)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOrder", new { id = order.Id }, order);
        }

        // DELETE: api/Orders/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }

            _context.Orders.Remove(order);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.Id == id);
        }
    }
}
