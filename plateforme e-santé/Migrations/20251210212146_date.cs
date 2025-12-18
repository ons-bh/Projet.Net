using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace plateforme_e_santé.Migrations
{
    /// <inheritdoc />
    public partial class date : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DateDelivrance",
                table: "Ordonnances",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "EstDelivree",
                table: "Ordonnances",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DateDelivrance",
                table: "Ordonnances");

            migrationBuilder.DropColumn(
                name: "EstDelivree",
                table: "Ordonnances");
        }
    }
}
