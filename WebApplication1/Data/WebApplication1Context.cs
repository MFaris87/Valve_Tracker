using System;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Data;

public class WebApplication1Context : DbContext
{
    public WebApplication1Context(DbContextOptions<WebApplication1Context> options) : base(options){}


    public DbSet<BikeModel> BikeModel { get; set; } = default!;
    public DbSet<Inspection> Inspection { get; set; } = default!;
    public DbSet<ShimStock> ShimStock { get; set; } = default!;
    public DbSet<ValveMeasurement> ValveMeasurement { get; set; } = default!;
    public DbSet<Motorcycle> Motorcycle { get; set; } = default!;

}
