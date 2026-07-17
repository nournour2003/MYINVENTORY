using MyAspProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MyAspProject.Data;
using Microsoft.AspNetCore.Authorization;

namespace MyAspProject.Controllers
{
    [Authorize]
    public class InventoryTransactionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public InventoryTransactionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. عرض سجل الحركات المخزنية
        public async Task<IActionResult> Index()
        {

            if (User.Identity.Name != "admin@warehous.com")
            {
                return RedirectToAction("Index", "Home");
            }
            var transactions = await _context.InventoryTransactions
                .Include(i => i.Product)
                .ToListAsync();
            return View(transactions);
        }

        // 2. صفحة إضافة حركة جديدة (GET)
        public IActionResult Create()
        {
            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name");
            return View();
        }

        // 3. حفظ الحركة وتحديث كمية المنتج تلقائياً مباشرة في قاعدة البيانات (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ProductId,Quantity,Type,Notes")] InventoryTransactions transaction)
        {
            if (ModelState.IsValid)
            {
                var product = await _context.Products.FindAsync(transaction.ProductId);
                if (product != null)
                {
                    // تحديث المخزون بناءً على نوع الحركة
                    if (transaction.Type == TransactionType.In)
                    {
                        product.Quantity += transaction.Quantity;
                    }
                    else if (transaction.Type == TransactionType.Out)
                    {
                        // التأكد من أن الكمية المتاحة تكفي للصادر
                        if (product.Quantity < transaction.Quantity)
                        {
                            ModelState.AddModelError("Quantity", "الكمية المطلوبة أكبر من الكمية المتاحة في المستودع!");
                            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", transaction.ProductId);
                            return View(transaction);
                        }
                        product.Quantity -= transaction.Quantity;
                    }

                    // إسناد تاريخ الحركة الحالي قبل الحفظ
                    transaction.TransactionDate = DateTime.Now;

                    // إضافة السجل مباشرة لقاعدة البيانات
                    _context.Add(transaction);
                    await _context.SaveChangesAsync();

                    return RedirectToAction(nameof(Index));
                }
            }

            ViewData["ProductId"] = new SelectList(_context.Products, "Id", "Name", transaction.ProductId);
            return View(transaction);
        }
    }
}