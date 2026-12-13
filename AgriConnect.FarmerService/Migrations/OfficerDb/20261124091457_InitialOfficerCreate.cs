using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriConnect.FarmerService.Migrations.OfficerDb
{
    /// <inheritdoc />
    public partial class InitialOfficerCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OfficerAdvisories",
                columns: table => new
                {
                    AdvisoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfficerName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Region = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    CropType = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    AdvisoryNotes = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfficerAdvisories", x => x.AdvisoryId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OfficerAdvisories");
        }
    }
}
