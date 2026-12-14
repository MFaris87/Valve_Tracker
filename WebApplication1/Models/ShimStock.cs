using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

public class ShimStock
{
    [Key]
    public int Id { get; set; }

    [Display(Name = "Owner")]
    public int OwnerId { get; set; }

    [Range(1.00, 4.00, ErrorMessage = "Shim size must be between 1.00 and 4.00 mm")]
    [Column(TypeName = "decimal(4,2)")]
    [Display(Name = "Shim Size (mm)")]
    public decimal ShimSizeMm { get; set; }

    [Range(0, 1000)]
    public int Quantity { get; set; }
}
