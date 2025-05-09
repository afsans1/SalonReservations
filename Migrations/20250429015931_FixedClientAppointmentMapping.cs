using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace rabberjackies.Migrations
{
    /// <inheritdoc />
    public partial class FixedClientAppointmentMapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Colour",
                table: "Esthetician",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NailTech_Type",
                table: "Esthetician",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Esthetician",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Colour",
                table: "Esthetician");

            migrationBuilder.DropColumn(
                name: "NailTech_Type",
                table: "Esthetician");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Esthetician");
        }
    }
}
