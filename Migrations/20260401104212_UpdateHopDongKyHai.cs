using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace QLyNhanSuABC.Migrations
{
    /// <inheritdoc />
    public partial class UpdateHopDongKyHai : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "NgayNhanVienKy",
                table: "HopDongs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "NgayQuanLyKy",
                table: "HopDongs",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NguoiKyQuanLy",
                table: "HopDongs",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "NhanVienDaKy",
                table: "HopDongs",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "QuanLyDaKy",
                table: "HopDongs",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NgayNhanVienKy",
                table: "HopDongs");

            migrationBuilder.DropColumn(
                name: "NgayQuanLyKy",
                table: "HopDongs");

            migrationBuilder.DropColumn(
                name: "NguoiKyQuanLy",
                table: "HopDongs");

            migrationBuilder.DropColumn(
                name: "NhanVienDaKy",
                table: "HopDongs");

            migrationBuilder.DropColumn(
                name: "QuanLyDaKy",
                table: "HopDongs");
        }
    }
}
