using System.ComponentModel.DataAnnotations;
namespace QLyNhanSuABC.Models;

public class TaiKhoan
{
    [Key]
    public int MaTK { get; set; }

    [Required]
    public string TenDangNhap { get; set; }

    [Required]
    public string MatKhau { get; set; }

    public string Role { get; set; } 

    public int? MaNV { get; set; }
    public NhanVien? NhanVien { get; set; }
}