using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAspProject.Data;
using MyAspProject.Models;

namespace MyAspProject.ControllersAPI
{

    [Authorize(Roles = "Admin")]
    [Route("api/SuppliersApi")]
    [ApiController]
    public class SuppliersApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SuppliersApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. GET: api/SuppliersApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Supplier>>> GetSuppliers()
        {

            
            return await _context.Suppliers.ToListAsync();
        }

        // 2. GET: api/SuppliersApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Supplier>> GetSupplier(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);

            if (supplier == null)
            {
                return NotFound(new { message = "الداعم/المورد غير موجود" });
            }

            return supplier;
        }

        // 3. POST: api/SuppliersApi
        [HttpPost]
        public async Task<ActionResult<Supplier>> PostSupplier(Supplier supplier)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSupplier), new { id = supplier.Id }, supplier);
        }

        // 4. PUT: api/SuppliersApi/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSupplier(int id, Supplier supplier)
        {
            if (id != supplier.Id)
            {
                return BadRequest(new { message = "المعرف غير متطابق" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Entry(supplier).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Suppliers.Any(e => e.Id == id))
                {
                    return NotFound(new { message = "الداعم غير موجود لتعديله" });
                }
                else
                {
                    throw;
                }
            }

            return Ok(new { message = "تم تعديل بيانات الداعم بنجاح" });
        }

        // 5. DELETE: api/SuppliersApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSupplier(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null)
            {
                return NotFound(new { message = "الداعم غير موجود لحذفه" });
            }

            _context.Suppliers.Remove(supplier);
            await _context.SaveChangesAsync();

            return Ok(new { message = "تم حذف الداعم بنجاح" });
        }
    }
}