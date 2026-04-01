using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QLyNhanSuABC.Migrations
{
    /// <inheritdoc />
    public partial class AddChamCong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ChamCongs",
                columns: table => new
                {
                    MaCC = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaNV = table.Column<int>(type: "int", nullable: false),
                    NhanVienMaNV = table.Column<int>(type: "int", nullable: true),
                    NgayCham = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TrangThai = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChamCongs", x => x.MaCC);
                    table.ForeignKey(
                        name: "FK_ChamCongs_NhanViens_NhanVienMaNV",
                        column: x => x.NhanVienMaNV,
                        principalTable: "NhanViens",
                        principalColumn: "MaNV");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ChamCongs_NhanVienMaNV",
                table: "ChamCongs",
                column: "NhanVienMaNV");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ChamCongs");
        }
    }
}
