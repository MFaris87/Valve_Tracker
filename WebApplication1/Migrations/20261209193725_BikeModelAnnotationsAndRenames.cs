using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebApplication1.Migrations;

/// <inheritdoc />
public partial class _20261209193725_BikeModelAnnotationsAndRenames : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "IntervelKm",
            table: "BikeModel",
            newName: "IntervalKm");

        migrationBuilder.RenameColumn(
            name: "IntakeVlavesPerCylinder",
            table: "BikeModel",
            newName: "IntakeValvesPerCylinder");

        migrationBuilder.RenameColumn(
            name: "ExhaustVlavesPerCylinder",
            table: "BikeModel",
            newName: "ExhaustValvesPerCylinder");

        migrationBuilder.RenameColumn(
            name: "CilinderCount",
            table: "BikeModel",
            newName: "CylinderCount");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "BikeModel",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(max)",
            oldNullable: true);

        migrationBuilder.AlterColumn<string>(
            name: "Make",
            table: "BikeModel",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(max)",
            oldNullable: true);

        migrationBuilder.AlterColumn<decimal>(
            name: "IntakeMinMm",
            table: "BikeModel",
            type: "decimal(4,2)",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AlterColumn<decimal>(
            name: "IntakeMaxMm",
            table: "BikeModel",
            type: "decimal(4,2)",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AlterColumn<decimal>(
            name: "ExhaustMinMm",
            table: "BikeModel",
            type: "decimal(4,2)",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int");

        migrationBuilder.AlterColumn<decimal>(
            name: "ExhaustMaxMm",
            table: "BikeModel",
            type: "decimal(4,2)",
            nullable: false,
            oldClrType: typeof(int),
            oldType: "int");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "IntervalKm",
            table: "BikeModel",
            newName: "IntervelKm");

        migrationBuilder.RenameColumn(
            name: "IntakeValvesPerCylinder",
            table: "BikeModel",
            newName: "IntakeVlavesPerCylinder");

        migrationBuilder.RenameColumn(
            name: "ExhaustValvesPerCylinder",
            table: "BikeModel",
            newName: "ExhaustVlavesPerCylinder");

        migrationBuilder.RenameColumn(
            name: "CylinderCount",
            table: "BikeModel",
            newName: "CilinderCount");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            table: "BikeModel",
            type: "nvarchar(max)",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100);

        migrationBuilder.AlterColumn<string>(
            name: "Make",
            table: "BikeModel",
            type: "nvarchar(max)",
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(50)",
            oldMaxLength: 50);

        migrationBuilder.AlterColumn<int>(
            name: "IntakeMinMm",
            table: "BikeModel",
            type: "int",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "decimal(4,2)");

        migrationBuilder.AlterColumn<int>(
            name: "IntakeMaxMm",
            table: "BikeModel",
            type: "int",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "decimal(4,2)");

        migrationBuilder.AlterColumn<int>(
            name: "ExhaustMinMm",
            table: "BikeModel",
            type: "int",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "decimal(4,2)");

        migrationBuilder.AlterColumn<int>(
            name: "ExhaustMaxMm",
            table: "BikeModel",
            type: "int",
            nullable: false,
            oldClrType: typeof(decimal),
            oldType: "decimal(4,2)");
    }
}
