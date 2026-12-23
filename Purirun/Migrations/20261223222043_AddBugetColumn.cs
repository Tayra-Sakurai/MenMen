using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purirun.Migrations;

/// <inheritdoc />
public partial class _20261223222043_AddBugetColumn : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<double>(
            name: "Budget",
            table: "Categories",
            type: "REAL",
            nullable: false,
            defaultValue: 0.0);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Budget",
            table: "Categories");
    }
}
