using Microsoft.CodeAnalysis;
using System.ComponentModel.DataAnnotations;

namespace MyAspProject.Models
{
    public class Category
    {
        [Key] // لتحديد أن هذا الحقل هو المفتاح الأساسي (Primary Key)
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم القسم مطلوب")] // حقل إجباري
        [StringLength(100, ErrorMessage = "اسم القسم لا يجب أن يتجاوز 100 حرف")]
        [Display(Name = "اسم القسم")]
        public string Name { get; set; }

        [Display(Name = "الوصف")]
        [StringLength(500)]
        public string? Description { get; set; } // علامة الاستفهام تعني أن الحقل اختياري (Nullable)

        // علاقة الربط: القسم الواحد يحتوي على العديد من المنتجات (One-to-Many)
        public ICollection<Product>? Products { get; set; }
    }
}