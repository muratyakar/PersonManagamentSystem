using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeaveDecisionService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Pozisyons",
                columns: table => new
                {
                    Ind = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PozisyonTipi = table.Column<int>(type: "int", nullable: true),
                    FirmaInd = table.Column<int>(type: "int", nullable: true),
                    SubeInd = table.Column<int>(type: "int", nullable: true),
                    BirimInd = table.Column<int>(type: "int", nullable: true),
                    PersonelInd = table.Column<int>(type: "int", nullable: true),
                    YoneticiInd = table.Column<int>(type: "int", nullable: true),
                    GorevId = table.Column<int>(type: "int", nullable: true),
                    CalismaTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PozisyonBasTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PozisyonBitTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PozisyonSuresiSaat = table.Column<int>(type: "int", nullable: true),
                    PozisyonSuresiDakika = table.Column<int>(type: "int", nullable: true),
                    PozisyonSuresi = table.Column<int>(type: "int", nullable: true),
                    Locked = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    KayK = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KayT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DegK = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DegT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OnaySureciInd = table.Column<int>(type: "int", nullable: true),
                    OnayAsamasi = table.Column<int>(type: "int", nullable: true),
                    OnayMetni = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Onaylandi = table.Column<bool>(type: "bit", nullable: false),
                    Reddedildi = table.Column<bool>(type: "bit", nullable: false),
                    Siralama = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pozisyons", x => x.Ind);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pozisyons");
        }
    }
}
