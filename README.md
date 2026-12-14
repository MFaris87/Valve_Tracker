<p align="center"><img src="docs/banner.svg" alt="Valve Tracker" width="100%"></p>

<p align="center">
  <img alt=".NET 11" src="https://img.shields.io/badge/.NET-11-512BD4?logo=dotnet&logoColor=white">
  <img alt="ASP.NET Core MVC" src="https://img.shields.io/badge/ASP.NET%20Core-MVC-C2410C">
  <img alt="EF Core" src="https://img.shields.io/badge/EF%20Core-11-14181F">
  <img alt="SQL Server" src="https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white">
</p>

# Valve Tracker

A web app for tracking motorcycle valve-clearance checks. Record your motor models and motorcycles, log each inspection, enter the measured clearance for every valve, and keep track of your shim stock.

Built with ASP.NET Core MVC, Entity Framework Core and SQL Server.

## Features

- **Motor models:** make, cylinder count, valves per cylinder, and the intake and exhaust clearance ranges from the service manual.
- **Motorcycles:** plate number, year and odometer, linked to a motor model.
- **Inspections:** date, odometer, who did the work, workshop, cost, and whether the valves were adjusted.
- **Valve measurements:** one row for every valve of the motorcycle, entered on the inspection's Edit page.
  - The spec range comes from the motor model.
  - The status (In spec, Tight or Loose) is worked out automatically.
  - Clearance after is calculated as `measured + shim before − shim after`.
- **Valve map:** the inspection Details page shows one card per cylinder, with a circle for each valve and its clearance.
- **Shim stock:** the shim sizes you have and how many.
- **Home page:** a step-by-step guide on how to use the system.

## Requirements

- [.NET 11 SDK](https://dotnet.microsoft.com/download)
- SQL Server, SQL Server Express or LocalDB
- (Optional) `dotnet-ef` to manage the database

## Getting started

1. Clone the repository and open the folder.

   ```bash
   git clone https://github.com/MFaris87/Valve_Tracker.git
   cd Valve_Tracker
   ```

2. Set the connection string in `WebApplication1/appsettings.json` to your own SQL Server:

   ```json
   "ConnectionStrings": {
     "DefaultConnectionString": "Server=(localdb)\\mssqllocaldb;Database=VcMS;Trusted_Connection=True;"
   }
   ```

   The app reads the key named `DefaultConnectionString`. If your connection string includes a password, keep it out of Git by using [user secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets) or `appsettings.Local.json`, which is git-ignored.

3. Create the database from the migrations:

   ```bash
   cd WebApplication1
   dotnet tool install --global dotnet-ef
   dotnet ef database update
   ```

4. Run the app:

   ```bash
   dotnet run
   ```

   Then open the address shown in the terminal.

## How to use it

Follow the steps on the Home page, in this order, because each record is linked to the one before it:

1. **Add a motor model**: the clearance range decides how many valve rows an inspection has.
2. **Register your motorcycle**: choose the motor model from step 1.
3. **Record an inspection**: pick the motorcycle, date and odometer.
4. **Enter the valve measurements**: open the inspection, choose Edit, and fill in the measured clearance and shims for each valve.
5. **Keep your shim stock**: record the shim sizes you have.

Measure with a cold engine, and use the clearance range from your motorcycle's service manual.

## Project structure

```
WebApplication1/
├── Controllers/   BikeModels, Motorcycles, Inspections, ShimStocks, Home
├── Models/        BikeModel, Motorcycle, Inspection, ValveMeasurement, ShimStock
├── Data/          WebApplication1Context (EF Core DbContext)
├── Migrations/    Database migrations
├── Views/         Razor views and partials
└── wwwroot/       CSS (css/site.css) and client libraries
VcMS/              SQL Server database project
```

## Data model

- A **BikeModel** has many **Motorcycles**.
- A **Motorcycle** has many **Inspections**.
- An **Inspection** has many **ValveMeasurements**, one per valve.
- **ShimStock** stands alone and lists the shims you own.

## Notes

- The server recalculates the spec range, status and clearance after on every save. It does not trust the values sent by the form.
- Clearance after must be between 0.00 and 1.00 mm, otherwise the inspection is not saved.

## Tech stack

ASP.NET Core MVC (.NET 11), Entity Framework Core 11, SQL Server, Razor views, Bootstrap and custom CSS, and plain JavaScript.
