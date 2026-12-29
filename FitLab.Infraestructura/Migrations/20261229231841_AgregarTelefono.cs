using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitLab.Infraestructura.Migrations
{
    /// <inheritdoc />
    public partial class AgregarTelefono : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "telefono",
                table: "Clientes",
                type: "TEXT",
                maxLength: 20,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "telefono",
                table: "Clientes");
        }
    }
}
