using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PersonService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Personels",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Soyad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TCKNO = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SicilNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IseBasTar = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IstenCikTar = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Eposta = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SGKNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DogumTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DogumYeri = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cinsiyet = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EngelDerecesi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Uyrugu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AskerlikID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TescilTarihi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KanGrubu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AnneAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BabaAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MedeniDurumu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EsCalismaDurumu = table.Column<bool>(type: "bit", nullable: true),
                    CocukSayisi = table.Column<int>(type: "int", nullable: true),
                    Adres = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdresDevami = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Ilce = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SehirId = table.Column<int>(type: "int", nullable: true),
                    Ulke = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PostaKodu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TelefonCep = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BTHBankAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BHNO = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BHIIBAN = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ADAdiSoyadi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ADTelefon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ADYakinlik = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CalismaTipi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SozlesmeTipi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SozlesmeBasTar = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SozlesmeBitTar = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PTGunSayisi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PTGunSaati = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PTTatilSuresi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PTSigortaGunSayisi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AsgariUcret = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Ucret = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    UcretPB = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UcretPeriyodu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Durum = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Resim = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Yoneticidir = table.Column<bool>(type: "bit", nullable: true),
                    FirmaInd = table.Column<int>(type: "int", nullable: true),
                    SubeInd = table.Column<int>(type: "int", nullable: true),
                    BirimInd = table.Column<int>(type: "int", nullable: true),
                    YoneticiInd = table.Column<int>(type: "int", nullable: true),
                    GorevInd = table.Column<int>(type: "int", nullable: true),
                    Locked = table.Column<bool>(type: "bit", nullable: true),
                    Deleted = table.Column<bool>(type: "bit", nullable: true),
                    KaydedenID = table.Column<int>(type: "int", nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DegID = table.Column<int>(type: "int", nullable: true),
                    DegTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personels", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Personels");
        }
    }
}
