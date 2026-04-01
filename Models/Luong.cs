using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace QLyNhanSuABC.Models;

public class Luong
{
    [Key]
    public int MaL { get; set; }

    public int MaNV { get; set; }

    [ForeignKey("MaNV")]
    public NhanVien? NhanVien { get; set; }

    public int Thang { get; set; }
    public int Nam { get; set; }
    public decimal LuongCoBan { get; set; }
    public decimal PhuCap { get; set; }
    public decimal KhauTru { get; set; }
    public decimal TongLuong { get; set; }
}