using System.ComponentModel.DataAnnotations;

namespace MyAspProject.Models
{
    public class Supplier
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المورد مطلوب")]
        [StringLength(150, ErrorMessage = "اسم المورد طويل جداً")]
        [Display(Name = "اسم المورد")]
        public string Name { get; set; }

        [Display(Name = "اسم الشخص المسؤول")]
        [StringLength(100)]
        public string? ContactName { get; set; }

        [Required(ErrorMessage = "رقم الهاتف مطلوب")]
        [Phone(ErrorMessage = "صيغة رقم الهاتف غير صحيحة")]
        [Display(Name = "رقم الهاتف")]
        public string Phone { get; set; }

        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة")]
        [Display(Name = "البريد الإلكتروني")]
        public string? Email { get; set; }

        [Display(Name = "العنوان")]
        [StringLength(250)]
        public string? Address { get; set; }

        // --- علاقة الربط ---
        // المورد الواحد يمكن أن يورّد لنا عدة منتجات
        public ICollection<Product>? Products { get; set; }
    }
}