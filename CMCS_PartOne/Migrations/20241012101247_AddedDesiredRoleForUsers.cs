using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMCS_PartOne.Migrations
{
    /// <inheritdoc />
    public partial class AddedDesiredRoleForUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "desiredRole",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "desiredRole",
                table: "AspNetUsers");
        }
    }
}
