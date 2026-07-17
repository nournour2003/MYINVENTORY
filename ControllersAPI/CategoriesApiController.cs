using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAspProject.Data;
using MyAspProject.Models;
using MyAspProject.Models;

namespace MyAspProject.ControllersAPI
{
    [Authorize(Roles ="Admin")]
    [Route("api/[controller]")]
    [ApiController] // هذه السمة تخبر النظام أن المتحكم مخصص للـ API فقط وليس للـ MVC
    public class CategoriesApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CategoriesApiController(ApplicationDbContext context)
        {

            _context = context;
        }

        // 1. GET: api/CategoriesApi (جلب كل الأقسام)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {

            return await _context.Categories.ToListAsync();
        }

        // 2. GET: api/CategoriesApi/5 (جلب قسم معين بواسطة الـ Id)
        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound(new { message = "القسم غير موجود" });
            }

            return category;
        }

        // 3. POST: api/CategoriesApi (إضافة قسم جديد)
        [HttpPost]
        public async Task<ActionResult<Category>> PostCategory(Category category)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            // يعيد كود 201 Created مع رابط الوصول للعنصر الجديد
            return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, category);
        }

        // 4. PUT: api/CategoriesApi/5 (تعديل قسم بالكامل)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategory(int id, Category category)
        {
            if (id != category.Id)
            {
                return BadRequest(new { message = "المعرف غير متطابق" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Entry(category).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Categories.Any(e => e.Id == id))
                {
                    return NotFound(new { message = "القسم المراد تعديله غير موجود" });
                }
                else
                {
                    throw;
                }
            }

            return Ok(new { message = "تم التعديل بنجاح" });
        }

        // 5. DELETE: api/CategoriesApi/5 (حذف قسم)
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound(new { message = "القسم غير موجود لحذفه" });
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return Ok(new { message = "تم حذف القسم بنجاح" });
        }
    }
}