using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkScheduleService.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CalısmaTakvimi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompanyId = table.Column<int>(type: "int", nullable: true),
                    BranchId = table.Column<int>(type: "int", nullable: true),
                    DepartmentId = table.Column<int>(type: "int", nullable: true),
                    CalendarName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Order = table.Column<int>(type: "int", nullable: true),
                    Day1 = table.Column<bool>(type: "bit", nullable: false),
                    Day2 = table.Column<bool>(type: "bit", nullable: false),
                    Day3 = table.Column<bool>(type: "bit", nullable: false),
                    Day4 = table.Column<bool>(type: "bit", nullable: false),
                    Day5 = table.Column<bool>(type: "bit", nullable: false),
                    Day6 = table.Column<bool>(type: "bit", nullable: false),
                    Day7 = table.Column<bool>(type: "bit", nullable: false),
                    Shift1Start = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Shift2Start = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Shift3Start = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Shift4Start = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Shift5Start = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Shift6Start = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Shift7Start = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Shift1End = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Shift2End = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Shift3End = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Shift4End = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Shift5End = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Shift6End = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Shift7End = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Break001 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Break002 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Break003 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Break004 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Break005 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Break006 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Break007 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LunchBreak1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LunchBreak2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LunchBreak3 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LunchBreak4 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LunchBreak5 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LunchBreak6 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LunchBreak7 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LunchBreak1End = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LunchBreak2End = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LunchBreak3End = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LunchBreak4End = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LunchBreak5End = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LunchBreak6End = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LunchBreak7End = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Locked = table.Column<bool>(type: "bit", nullable: false),
                    Deleted = table.Column<bool>(type: "bit", nullable: false),
                    CreatedBy = table.Column<int>(type: "int", nullable: true),
                    UpdatedBy = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdatedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CalısmaTakvimi", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CalısmaTakvimi");
        }
    }
}
