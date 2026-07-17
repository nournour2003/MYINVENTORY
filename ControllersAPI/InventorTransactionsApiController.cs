using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAspProject.Data;
using MyAspProject.Models;

namespace MyAspProject.ControllersAPI
{

    [Authorize(Roles = "Admin")]
    [Route("api/InventorTransactionsApi")]
    [ApiController]
    public class StockMovementsApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StockMovementsApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. GET: api/StockMovementsApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<InventoryTransactions>>> GetStockMovements()
        {
            return await _context.InventoryTransactions.ToListAsync();
        }

        // 2. GET: api/StockMovementsApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<InventoryTransactions>> GetStockMovement(int id)
        {
            var movement = await _context.InventoryTransactions.FindAsync(id);

            if (movement == null)
            {
                return NotFound(new { message = "حركة المخزن غير موجودة" });
            }

            return movement;
        }

        // 3. POST: api/StockMovementsApi
        [HttpPost]
        public async Task<ActionResult<InventoryTransactions>> PostStockMovement(InventoryTransactions movement)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.InventoryTransactions.Add(movement);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStockMovement), new { id = movement.Id }, movement);
        }

        // 4. PUT: api/StockMovementsApi/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStockMovement(int id, InventoryTransactions movement)
        {
            if (id != movement.Id)
            {
                return BadRequest(new { message = "المعرف غير متطابق" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Entry(movement).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.InventoryTransactions.Any(e => e.Id == id))
                {
                    return NotFound(new { message = "الحركة المراد تعديلها غير موجودة" });
                }
                else
                {
                    throw;
                }
            }

            return Ok(new { message = "تم تعديل حركة المخزن بنجاح" });
        }

        // 5. DELETE: api/StockMovementsApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStockMovement(int id)
        {
            var movement = await _context.InventoryTransactions.FindAsync(id);
            if (movement == null)
            {
                return NotFound(new { message = "الحركة غير موجودة لحذفها" });
            }

            _context.InventoryTransactions.Remove(movement);
            await _context.SaveChangesAsync();

            return Ok(new { message = "تم حذف حركة المخزن بنجاح" });
        }
    }
}