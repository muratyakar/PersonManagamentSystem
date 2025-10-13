using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EducationService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OkulPersonels",
                columns: table => new
                {
                    Ind = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirmaInd = table.Column<int>(type: "int", nullable: true),
                    SubeInd = table.Column<int>(type: "int", nullable: true),
                    BirimInd = table.Column<int>(type: "int", nullable: true),
                    PersonelInd = table.Column<int>(type: "int", nullable: true),
                    Durumu = table.Column<int>(type: "int", nullable: true),
                    Seviyesi = table.Column<int>(type: "int", nullable: true),
                    KurumAdi = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MezuniyetTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Locked = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    KayK = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    KayT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DegK = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DegT = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OkulPersonels", x => x.Ind);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OkulPersonels");
        }
    }
}
