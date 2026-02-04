using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CMCS_PartOne.Migrations
{
    /// <inheritdoc />
    public partial class addedClaimPolicy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ClaimPolicy",
                columns: table => new
                {
                    ClaimPolicyID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaxHoursWorked = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaxHourlyRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MaxClaimDurationDays = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClaimPolicy", x => x.ClaimPolicyID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ClaimPolicy");
        }
    }
}
