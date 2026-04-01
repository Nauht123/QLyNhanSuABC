using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace QLyNhanSuABC.Models;

public class HopDong
{
    [Key]
    public int MaHD { get; set; }

    public int MaNV { get; set; }

    [ForeignKey("MaNV")]
    public NhanVien? NhanVien { get; set; }

    [Required]
    public string LoaiHD { get; set; }

    public DateTime NgayBatDau { get; set; }
    public DateTime? NgayKetThuc { get; set; }

    public string TrangThai { get; set; }
    // "Chờ ký" → "Nhân viên đã ký" → "Đang hiệu lực" → "Hết hạn" / "Đã chấm dứt"

    // ✅ Chữ ký 2 bên
    public bool NhanVienDaKy { get; set; } = false;
    public DateTime? NgayNhanVienKy { get; set; }

    public bool QuanLyDaKy { get; set; } = false;
    public DateTime? NgayQuanLyKy { get; set; }
    public string? NguoiKyQuanLy { get; set; }

    public string? GhiChu { get; set; }
    public string? NguoiCapNhat { get; set; }
    public DateTime? NgayCapNhat { get; set; }
}