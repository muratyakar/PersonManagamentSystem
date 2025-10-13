using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeaveApprovalService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IzinOnay",
                columns: table => new
                {
                    Ind = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OnayTuru = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    OSAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    OSAciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    FirmaInd = table.Column<int>(type: "int", nullable: true),
                    SubeInd = table.Column<int>(type: "int", nullable: true),
                    Y1Ind = table.Column<int>(type: "int", nullable: true),
                    Y2Ind = table.Column<int>(type: "int", nullable: true),
                    Y3Ind = table.Column<int>(type: "int", nullable: true),
                    Y4Ind = table.Column<int>(type: "int", nullable: true),
                    Y5Ind = table.Column<int>(type: "int", nullable: true),
                    Y6Ind = table.Column<int>(type: "int", nullable: true),
                    Locked = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    KayK = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    KayT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DegK = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DegT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IzinOnay", x => x.Ind);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IzinOnay");
        }
    }
}
