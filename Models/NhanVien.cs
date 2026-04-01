using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace QLyNhanSuABC.Models;

public class NhanVien
{
    [Key]
    public int MaNV { get; set; }

    [Required]
    public string HoTen { get; set; }
    public DateTime NgaySinh { get; set; }
    public string GioiTinh { get; set; }
    public string SDT { get; set; }
    public string Email { get; set; }

    public int MaPB { get; set; }
    [ForeignKey("MaPB")] 
    public PhongBan? PhongBan { get; set; }

    public int MaCV { get; set; }
    [ForeignKey("MaCV")] 
    public ChucVu? ChucVu { get; set; }
}