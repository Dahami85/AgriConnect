using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AgriConnect.FarmerService.Migrations.AdminDb
{
    /// <inheritdoc />
    public partial class intialAdminCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdminRecords",
                columns: table => new
                {
                    AdminId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdminName = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    ActionTitle = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    TargetModule = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Remarks = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminRecords", x => x.AdminId);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdminRecords");
        }
    }
}
