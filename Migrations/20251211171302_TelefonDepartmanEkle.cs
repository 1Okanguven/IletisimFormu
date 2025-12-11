using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IletisimFormu.Migrations
{
    /// <inheritdoc />
    public partial class TelefonDepartmanEkle : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "ContactMessages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Phone",
                table: "ContactMessages",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Department",
                table: "ContactMessages");

            migrationBuilder.DropColumn(
                name: "Phone",
                table: "ContactMessages");
        }
    }
}
