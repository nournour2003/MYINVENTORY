using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyAspProject.Models
{
    public class InventoryTransactions
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "المنتج")]
        public int ProductId { get; set; } // ربط الحركة بمنتج معين

        [ForeignKey("ProductId")]
        public Product? Product { get; set; }

        [Required(ErrorMessage = "الكمية مطلوبة")]
        [Range(1, int.MaxValue, ErrorMessage = "يجب أن تكون الكمية 1 أو أكثر")]
        [Display(Name = "الكمية")]
        public int Quantity { get; set; }

        [Required]
        [Display(Name = "نوع الحركة")]
        public TransactionType Type { get; set; } // (وارد أو صادر) سنعرفها بالأسفل

        [Required]
        [Display(Name = "تاريخ الحركة")]
        public DateTime TransactionDate { get; set; } = DateTime.Now;

        [Display(Name = "ملاحظات")]
        [StringLength(500)]
        public string? Notes { get; set; }
    }

    // "Enum" لتحديد خيارات نوع الحركة بشكل ثابت ونظيف
    public enum TransactionType
    {
        [Display(Name = "وارد (إضافة مخزون)")]
        In,

        [Display(Name = "صادر (سحب مخزون)")]
        Out
    }
}