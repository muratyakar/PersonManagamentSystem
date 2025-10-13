using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeaveService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Izin",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TopluInd = table.Column<int>(type: "int", nullable: true),
                    FirmaInd = table.Column<int>(type: "int", nullable: true),
                    SubeInd = table.Column<int>(type: "int", nullable: true),
                    BirimInd = table.Column<int>(type: "int", nullable: true),
                    PersonelInd = table.Column<int>(type: "int", nullable: true),
                    IzinSuresi = table.Column<int>(type: "int", nullable: true),
                    IzinSuresiSaat = table.Column<int>(type: "int", nullable: true),
                    IzinSuresiDk = table.Column<int>(type: "int", nullable: true),
                    IzinBasZamani = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IzinBitZamani = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsbasiZamani = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IzinAdresi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IzinTipi = table.Column<int>(type: "int", nullable: false),
                    DigerAciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KullanimDurumu = table.Column<bool>(type: "bit", nullable: true),
                    TelafiYapildimi = table.Column<bool>(type: "bit", nullable: true),
                    TelafiSuresi = table.Column<int>(type: "int", nullable: true),
                    TelafiSuresiSaat = table.Column<int>(type: "int", nullable: true),
                    TelafiSuresiDk = table.Column<int>(type: "int", nullable: true),
                    VekaletInd = table.Column<int>(type: "int", nullable: true),
                    Locked = table.Column<bool>(type: "bit", nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: true),
                    KayK = table.Column<int>(type: "int", nullable: true),
                    KayT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DegK = table.Column<int>(type: "int", nullable: true),
                    DegT = table.Column<DateTime>(type: "datetime2", nullable: true),
                    OnaySureciInd = table.Column<int>(type: "int", nullable: true),
                    OnayAsamasi = table.Column<int>(type: "int", nullable: true),
                    OnayMetni = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Onaylandi = table.Column<bool>(type: "bit", nullable: true),
                    Reddedildi = table.Column<bool>(type: "bit", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Izin", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Izin");
        }
    }
}
