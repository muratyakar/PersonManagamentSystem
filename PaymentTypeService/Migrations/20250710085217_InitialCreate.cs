using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PaymentTypeService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EkOdemeTurs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Order = table.Column<int>(type: "int", nullable: true),
                    CompanyId = table.Column<int>(type: "int", nullable: true),
                    Type = table.Column<int>(type: "int", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentFeeJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentMethodJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentPeriodJson = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HasEndDate = table.Column<bool>(type: "bit", nullable: true),
                    HasFile = table.Column<bool>(type: "bit", nullable: true),
                    HasChild = table.Column<bool>(type: "bit", nullable: true),
                    HasMaternity = table.Column<bool>(type: "bit", nullable: true),
                    HasInsurance = table.Column<bool>(type: "bit", nullable: true),
                    HasInternationalTravel = table.Column<bool>(type: "bit", nullable: true),
                    HasDomesticTravel = table.Column<bool>(type: "bit", nullable: true),
                    HasPayroll = table.Column<bool>(type: "bit", nullable: true),
                    HasMail = table.Column<bool>(type: "bit", nullable: true),
                    HasInstallment = table.Column<bool>(type: "bit", nullable: true),
                    HasRate = table.Column<bool>(type: "bit", nullable: true),
                    IsLocked = table.Column<bool>(type: "bit", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EkOdemeTurs", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EkOdemeTurs");
        }
    }
}
