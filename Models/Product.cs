using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

 namespace MyAspProject.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "اسم المنتج مطلوب")]
        [StringLength(150, ErrorMessage = "اسم المنتج طويل جداً")]
        [Display(Name = "اسم المنتج")]
        public string Name { get; set; }

        [Display(Name = "الوصف")]
        [StringLength(500)]
        public string? Description { get; set; }

        [Required(ErrorMessage = "الكمية مطلوبة")]
        [Range(0, int.MaxValue, ErrorMessage = "الكمية لا يمكن أن تكون بالسالب")]
        [Display(Name = "الكمية الحالية")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "السعر مطلوب")]
        [Range(0.01, double.MaxValue, ErrorMessage = "السعر يجب أن يكون أكبر من صفر")]
        [Column(TypeName = "decimal(18,2)")] // لتحديد دقة الرقم العشري في قاعدة البيانات
        [Display(Name = "السعر")]
        public decimal Price { get; set; }

        [Display(Name = "باركود المنتج")]
        public string? Barcode { get; set; }

        [Display(Name = "تاريخ الإضافة")]
        public DateTime CreatedAt { get; set; } = DateTime.Now; // يعطي تاريخ اليوم تلقائياً

        // --- علاقة الربط مع القسم (Category) ---
        [Required(ErrorMessage = "يجب اختيار قسم للمنتج")]
        [Display(Name = "القسم")]
        public int CategoryId { get; set; } // المفتاح الأجنبي Foreign Key

        [ForeignKey("CategoryId")]
        public Category? Category { get; set; } // Navigation Property

        // --- علاقة الربط مع المورد (Supplier) ---
        [Required(ErrorMessage = "يجب اختيار المورد للمنتج")]
        [Display(Name = "المورد")]
        public int SupplierId { get; set; } // المفتاح الأجنبي للمورد

        [ForeignKey("SupplierId")]
        public Supplier? Supplier { get; set; }
    }
}