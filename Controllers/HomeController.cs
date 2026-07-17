using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAspProject.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace MyAspProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // إذا كان المستخدم مسجل دخوله بالفعل، نقوم بنقله المناسب بناءً على صلاحيته
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                if (User.Identity.Name == "admin@warehous.com")
                {
                    return RedirectToAction("Dashboard");
                }
                // المستخدم العادي يبقى في صفحة الـ Index
            }
            return View();
        }

        [Authorize]
        public async Task<IActionResult> Dashboard()
        {
            // 🔐 حماية الإدارة: طرد المستخدم العادي فوراً للـ Index لمنعه من رؤية المخزن
            if (User.Identity.Name != "admin@warehous.com")
            {
                return RedirectToAction("Index");
            }

            ViewBag.CategoriesCount = await _context.Categories.CountAsync();
            ViewBag.ProductsCount = await _context.Products.CountAsync();
            ViewBag.SuppliersCount = await _context.Suppliers.CountAsync();
            ViewBag.TransactionsCount = await _context.InventoryTransactions.CountAsync();

            var latestTransactions = await _context.InventoryTransactions
                .Include(t => t.Product)
                .OrderByDescending(t => t.TransactionDate)
                .Take(5)
                .ToListAsync();

            return View(latestTransactions);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}