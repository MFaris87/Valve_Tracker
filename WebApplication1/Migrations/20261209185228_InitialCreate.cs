using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations;

/// <inheritdoc />
public partial class _20261209185228_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "BikeModel",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Make = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CilinderCount = table.Column<int>(type: "int", nullable: false),
                IntakeVlavesPerCylinder = table.Column<int>(type: "int", nullable: false),
                ExhaustVlavesPerCylinder = table.Column<int>(type: "int", nullable: false),
                AdjustType = table.Column<int>(type: "int", nullable: false),
                IntakeMinMm = table.Column<int>(type: "int", nullable: false),
                IntakeMaxMm = table.Column<int>(type: "int", nullable: false),
                ExhaustMinMm = table.Column<int>(type: "int", nullable: false),
                ExhaustMaxMm = table.Column<int>(type: "int", nullable: false),
                IntervelKm = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_BikeModel", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ShimStock",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OwnerId = table.Column<int>(type: "int", nullable: false),
                ShimSizeMm = table.Column<int>(type: "int", nullable: false),
                Quantity = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ShimStock", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Motorcycle",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                OwnerId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                BikeModelId = table.Column<int>(type: "int", nullable: false),
                PlateNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Year = table.Column<int>(type: "int", nullable: false),
                NickName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                CurrentOdometerKm = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Motorcycle", x => x.Id);
                table.ForeignKey(
                    name: "FK_Motorcycle_BikeModel_BikeModelId",
                    column: x => x.BikeModelId,
                    principalTable: "BikeModel",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "Inspection",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                MotorcycleId = table.Column<int>(type: "int", nullable: false),
                InspectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                OdometerKm = table.Column<int>(type: "int", nullable: false),
                PerformedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                WorkshopName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Cost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                Adjusted = table.Column<bool>(type: "bit", nullable: true),
                Notes = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Inspection", x => x.Id);
                table.ForeignKey(
                    name: "FK_Inspection_Motorcycle_MotorcycleId",
                    column: x => x.MotorcycleId,
                    principalTable: "Motorcycle",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "ValveMeasurement",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                InspectionId = table.Column<int>(type: "int", nullable: false),
                CylinderNo = table.Column<int>(type: "int", nullable: false),
                ValveType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                Position = table.Column<int>(type: "int", nullable: false),
                MeasuredMm = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                SpecMinMm = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                SpecMaxMm = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Status = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ShimBefore = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                ShimAfter = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                ClearanceAfterMm = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ValveMeasurement", x => x.Id);
                table.ForeignKey(
                    name: "FK_ValveMeasurement_Inspection_InspectionId",
                    column: x => x.InspectionId,
                    principalTable: "Inspection",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Inspection_MotorcycleId",
            table: "Inspection",
            column: "MotorcycleId");

        migrationBuilder.CreateIndex(
            name: "IX_Motorcycle_BikeModelId",
            table: "Motorcycle",
            column: "BikeModelId");

        migrationBuilder.CreateIndex(
            name: "IX_ValveMeasurement_InspectionId",
            table: "ValveMeasurement",
            column: "InspectionId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ShimStock");

        migrationBuilder.DropTable(
            name: "ValveMeasurement");

        migrationBuilder.DropTable(
            name: "Inspection");

        migrationBuilder.DropTable(
            name: "Motorcycle");

        migrationBuilder.DropTable(
            name: "BikeModel");
    }
}
