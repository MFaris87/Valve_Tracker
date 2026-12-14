using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

public class BikeModel
{
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "Make is required")]
    [StringLength(50)]
    public string? Make { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 2)]
    public string? Name { get; set; }

    [Range(1, 12, ErrorMessage = "Cylinders must be between 1 and 12")]
    [Display(Name = "Cylinder Count")]
    public int CylinderCount { get; set; }

    [Range(0, 6)]
    [Display(Name = "Intake Valves / Cylinder")]
    public int IntakeValvesPerCylinder { get; set; }

    [Range(0, 6)]
    [Display(Name = "Exhaust Valves / Cylinder")]
    public int ExhaustValvesPerCylinder { get; set; }

    [Display(Name = "Adjust Type")]   // 1 = Screw, 2 = Shim
    public int AdjustType { get; set; }

    [Range(0.01, 1.00)]
    [Column(TypeName = "decimal(4,2)")]
    [Display(Name = "Intake Min (mm)")]
    public decimal IntakeMinMm { get; set; }

    [Range(0.01, 1.00)]
    [Column(TypeName = "decimal(4,2)")]
    [Display(Name = "Intake Max (mm)")]
    public decimal IntakeMaxMm { get; set; }

    [Range(0.01, 1.00)]
    [Column(TypeName = "decimal(4,2)")]
    [Display(Name = "Exhaust Min (mm)")]
    public decimal ExhaustMinMm { get; set; }

    [Range(0.01, 1.00)]
    [Column(TypeName = "decimal(4,2)")]
    [Display(Name = "Exhaust Max (mm)")]
    public decimal ExhaustMaxMm { get; set; }

    [Range(1000, 100000)]
    [Display(Name = "Interval (km)")]
    public int IntervalKm { get; set; }
}
