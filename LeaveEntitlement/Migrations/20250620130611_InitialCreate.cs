using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeaveEntitlementService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "IzinHakedis",
                columns: table => new
                {
                    Ind = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TopluInd = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    FirmaInd = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    SubeInd = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    BirimInd = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    PersonelId = table.Column<int>(type: "int", nullable: true),
                    HakedeSuresiGun = table.Column<int>(type: "int", nullable: false),
                    HakedeSuresiSaat = table.Column<int>(type: "int", nullable: false),
                    HakedeSuresiDk = table.Column<int>(type: "int", nullable: false),
                    SonrakiHakEdisZamani = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IzinTipi = table.Column<int>(type: "int", nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    Reddedildi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IzinHakedis", x => x.Ind);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "IzinHakedis");
        }
    }
}
