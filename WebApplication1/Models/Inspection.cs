using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

public class Inspection
{
    [Key]
    public int Id { get; set; }

    [Display(Name = "Motorcycle")]
    public int MotorcycleId { get; set; }

    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [Display(Name = "Inspection Date")]
    public DateTime InspectionDate { get; set; }

    [Range(0, 1000000)]
    [Display(Name = "Odometer (km)")]
    public int OdometerKm { get; set; }

    [StringLength(20)]
    [RegularExpression("^(Self|Dealer|Mechanic)$", ErrorMessage = "Must be Self, Dealer or Mechanic")]
    [Display(Name = "Performed By")]
    public string? PerformedBy { get; set; } //Self | Dealer | Mechanic

    [StringLength(100)]
    [Display(Name = "Workshop")]
    public string? WorkshopName { get; set; }

    [Range(0, 100000)]
    [Column(TypeName = "decimal(10,2)")]
    [DataType(DataType.Currency)]
    public decimal? Cost { get; set; }

    public bool? Adjusted { get; set; } //True | False | Null

    [StringLength(1000)]
    [DataType(DataType.MultilineText)]
    public string? Notes { get; set; }

    public Motorcycle? Motorcycle { get; set; }

    public List<ValveMeasurement> Measurements { get; set; } = new();
}
