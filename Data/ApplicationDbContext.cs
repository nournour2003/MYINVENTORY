
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyAspProject.Models; // لكي يقرأ المودلز (المنتجات، الأقسام، إلخ) من مجلد Models
using MyAspProject.Data;
namespace MyAspProject.Data
{
    // يرث من IdentityDbContext ليتضمن جداول تسجيل الدخول والخروج تلقائياً
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // تسجيل جداول نظام إدارة المستودعات الخاص بك في قاعدة البيانات
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<InventoryTransactions> InventoryTransactions { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // هذا السطر أساسي ومهم جداً عند استخدام Identity لمنع حدوث مشاكل في مفاتيح الجداول الأساسية
            base.OnModelCreating(builder);

            // تحديد إعدادات الدقة الرقمية لسعر المنتج لحمايته من التحذيرات أو الأخطاء في SQL Server
            builder.Entity<Product>()
                .Property(p => p.Price)
                .HasColumnType("decimal(18,2)");
        }
    }
}