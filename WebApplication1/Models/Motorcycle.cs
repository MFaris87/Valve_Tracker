using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models;

public class Motorcycle
{
    [Key]
    public int Id { get; set; }

    [StringLength(450)]
    [Display(Name = "Owner")]
    public string? OwnerId { get; set; }

    [Display(Name = "Bike Model")]
    public int BikeModelId { get; set; }

    [Required(ErrorMessage = "Plate number is required")]
    [StringLength(20)]
    [Display(Name = "Plate No")]
    public string? PlateNo { get; set; }

    [Range(1900, 2100, ErrorMessage = "Enter a valid year")]
    public int Year { get; set; }

    [StringLength(50)]
    [Display(Name = "Nickname")]
    public string? NickName { get; set; }

    [Range(0, 1000000)]
    [Display(Name = "Current Odometer (km)")]
    public int CurrentOdometerKm { get; set; }

    public BikeModel? BikeModel { get; set; }
}
