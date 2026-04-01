using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QLyNhanSuABC.Migrations
{
    /// <inheritdoc />
    public partial class UpdateChamCong : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChamCongs_NhanViens_NhanVienMaNV",
                table: "ChamCongs");

            migrationBuilder.DropIndex(
                name: "IX_ChamCongs_NhanVienMaNV",
                table: "ChamCongs");

            migrationBuilder.DropColumn(
                name: "NhanVienMaNV",
                table: "ChamCongs");

            migrationBuilder.AddColumn<DateTime>(
                name: "GioRa",
                table: "ChamCongs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GioVao",
                table: "ChamCongs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SoCong",
                table: "ChamCongs",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "SoGioLam",
                table: "ChamCongs",
                type: "float",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Luongs_MaNV",
                table: "Luongs",
                column: "MaNV");

            migrationBuilder.CreateIndex(
                name: "IX_ChamCongs_MaNV",
                table: "ChamCongs",
                column: "MaNV");

            migrationBuilder.AddForeignKey(
                name: "FK_ChamCongs_NhanViens_MaNV",
                table: "ChamCongs",
                column: "MaNV",
                principalTable: "NhanViens",
                principalColumn: "MaNV",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Luongs_NhanViens_MaNV",
                table: "Luongs",
                column: "MaNV",
                principalTable: "NhanViens",
                principalColumn: "MaNV",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ChamCongs_NhanViens_MaNV",
                table: "ChamCongs");

            migrationBuilder.DropForeignKey(
                name: "FK_Luongs_NhanViens_MaNV",
                table: "Luongs");

            migrationBuilder.DropIndex(
                name: "IX_Luongs_MaNV",
                table: "Luongs");

            migrationBuilder.DropIndex(
                name: "IX_ChamCongs_MaNV",
                table: "ChamCongs");

            migrationBuilder.DropColumn(
                name: "GioRa",
                table: "ChamCongs");

            migrationBuilder.DropColumn(
                name: "GioVao",
                table: "ChamCongs");

            migrationBuilder.DropColumn(
                name: "SoCong",
                table: "ChamCongs");

            migrationBuilder.DropColumn(
                name: "SoGioLam",
                table: "ChamCongs");

            migrationBuilder.AddColumn<int>(
                name: "NhanVienMaNV",
                table: "ChamCongs",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChamCongs_NhanVienMaNV",
                table: "ChamCongs",
                column: "NhanVienMaNV");

            migrationBuilder.AddForeignKey(
                name: "FK_ChamCongs_NhanViens_NhanVienMaNV",
                table: "ChamCongs",
                column: "NhanVienMaNV",
                principalTable: "NhanViens",
                principalColumn: "MaNV");
        }
    }
}
