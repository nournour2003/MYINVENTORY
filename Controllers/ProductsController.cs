using MyAspProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyAspProject.Data;
using Microsoft.AspNetCore.Authorization;

namespace MyAspProject.Controllers
{
    [Authorize]
    public class ProductsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. عرض المنتجات
        public async Task<IActionResult> Index()
        {
            if (User.Identity.Name != "admin@warehous.com")
            {
                return RedirectToAction("Index" ,"Home");
            }
            var products = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .ToListAsync();
            return View(products);
        }

        // 2. صفحة إضافة منتج (GET)
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name");
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "Id", "Name");
            return View();
        }

        // 3. حفظ المنتج (POST) + توليد حركة مخزنية تلقائية
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Description,Quantity,Price,Barcode,CategoryId,SupplierId")] Product product)
        {
            if (ModelState.IsValid)
            {
                product.CreatedAt = DateTime.Now;
                _context.Add(product);
                await _context.SaveChangesAsync(); // الحفظ أولاً ليتولد الـ Id للمنتج

                // إذا دخل المنتج ومعه كمية ابتدائية، نسجل له حركة "وارد" تلقائياً
                if (product.Quantity > 0)
                {
                    var transaction = new InventoryTransactions
                    {
                        ProductId = product.Id,
                        Quantity = product.Quantity,
                        Type = TransactionType.In, // وارد
                        TransactionDate = DateTime.Now,
                        Notes = $"رصيد افتتاحي تلقائي للمنتج الجديد: {product.Name}"
                    };
                    _context.InventoryTransactions.Add(transaction);
                    await _context.SaveChangesAsync();
                }

                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "Id", "Name", product.SupplierId);
            return View(product);
        }

        // 4. صفحة التعديل (GET)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "Id", "Name", product.SupplierId);
            return View(product);
        }

        // 5. حفظ تعديل المنتج (POST) + تتبع الفارق في الكمية تلقائياً
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description,Quantity,Price,Barcode,CategoryId,SupplierId,CreatedAt")] Product product)
        {
            if (id != product.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // جلب النسخة الحالية المخزنة في قاعدة البيانات قبل التعديل لمعرفة الكمية القديمة
                    var oldProduct = await _context.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
                    if (oldProduct == null) return NotFound();

                    int diff = product.Quantity - oldProduct.Quantity;

                    _context.Update(product);
                    await _context.SaveChangesAsync();
                    // إذا تغيرت الكمية صعوداً أو نزولاً نقوم بتسجيل الأثر
                    if (diff != 0)
                    {
                        var transaction = new InventoryTransactions
                        {
                            ProductId = product.Id,
                            Quantity = Math.Abs(diff), // دائمًا قيمة موجبة في جدول الحركات
                            Type = diff > 0 ? TransactionType.In : TransactionType.Out, // إذا الزيادة موجبة فهي وارد، سالبة فهي صادر
                            TransactionDate = DateTime.Now,
                            Notes = $"تعديل كمية يدوي من شاشة المنتجات (الكمية السابقة: {oldProduct.Quantity} -> الحالية: {product.Quantity})"
                        };
                        _context.InventoryTransactions.Add(transaction);
                        await _context.SaveChangesAsync();
                    }
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Products.Any(e => e.Id == id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "Id", "Name", product.CategoryId);
            ViewData["SupplierId"] = new SelectList(_context.Suppliers, "Id", "Name", product.SupplierId);
            return View(product);
        }

        // 6. صفحة الحذف (GET)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (product == null) return NotFound();

            return View(product);
        }

        // 7. الحذف الفعلي (POST) + تصفير المخزن تلقائياً كحركة "صادر" قبل الحذف
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product != null)
            {
                // إذا كان للمنتج بضاعة متبقية، نسجل حركة خروج كامل الكمية تصفيةً للمخزن قبل الحذف الفعلي
                if (product.Quantity > 0)
                {
                    var transaction = new InventoryTransactions
                    {
                        ProductId = product.Id,
                        Quantity = product.Quantity,
                        Type = TransactionType.Out, // صادر تصفية
                        TransactionDate = DateTime.Now,
                        Notes = $"حركة صادر تلقائية (تصفية مخزن) بسبب حذف المنتج نهائياً من النظام: {product.Name}"
                    };
                    _context.InventoryTransactions.Add(transaction);
                }

                _context.Products.Remove(product);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}