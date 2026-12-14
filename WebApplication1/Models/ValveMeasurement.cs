using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models;

public class ValveMeasurement
{
    [Key]
    public int Id { get; set; }

    [Display(Name = "Inspection")]
    public int InspectionId { get; set; }

    [Range(1, 12)]
    [Display(Name = "Cylinder No")]
    public int CylinderNo { get; set; }

    [Required]
    [StringLength(10)]
    [RegularExpression("^(Intake|Exhaust)$", ErrorMessage = "Must be Intake or Exhaust")]
    [Display(Name = "Valve Type")]
    public string? ValveType { get; set; } // Intake | Exhaust

    [Range(1, 2, ErrorMessage = "1 = left, 2 = right")]
    public int Position { get; set; } // 1=left, 2=right

    [Range(0, 1.00)]
    [Column(TypeName = "decimal(4,2)")]
    [Display(Name = "Measured (mm)")]
    public decimal MeasuredMm { get; set; }

    [Range(0, 1.00)]
    [Column(TypeName = "decimal(4,2)")]
    [Display(Name = "Spec Min (mm)")]
    public decimal SpecMinMm { get; set; }

    [Range(0, 1.00)]
    [Column(TypeName = "decimal(4,2)")]
    [Display(Name = "Spec Max (mm)")]
    public decimal SpecMaxMm { get; set; }

    [StringLength(10)]
    [RegularExpression("^(InSpec|Tight|Loose)$", ErrorMessage = "Must be InSpec, Tight or Loose")]
    public string? Status { get; set; } // InSpec | Tight | Loose

    [Range(0, 10)]
    [Column(TypeName = "decimal(4,2)")]
    [Display(Name = "Shim Before (mm)")]
    public decimal ShimBefore { get; set; }

    [Range(0, 10)]
    [Column(TypeName = "decimal(4,2)")]
    [Display(Name = "Shim After (mm)")]
    public decimal ShimAfter { get; set; }

    [Range(0, 1.00)]
    [Column(TypeName = "decimal(4,2)")]
    [Display(Name = "Clearance After (mm)")]
    public decimal ClearanceAfterMm { get; set; }

    public Inspection? Inspection { get; set; }
}
