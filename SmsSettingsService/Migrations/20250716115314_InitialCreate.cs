using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmsSettingsService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SmsAyarlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: true),
                    CreditsLoaded = table.Column<int>(type: "int", nullable: true),
                    CreditsUsed = table.Column<int>(type: "int", nullable: true),
                    CreditsRemaining = table.Column<int>(type: "int", nullable: true),
                    SmsUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SmsPassword = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SmsOr = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SmsOriginator = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Locked = table.Column<bool>(type: "bit", nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: true),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    BranchId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SmsAyarlar", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SmsAyarlar");
        }
    }
}
