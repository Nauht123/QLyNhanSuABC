using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace QLyNhanSuABC.Models;

public class ChamCong
{
    [Key]
    public int MaCC { get; set; }

    public int MaNV { get; set; }

    [ForeignKey("MaNV")]
    public NhanVien? NhanVien { get; set; }

    public DateTime NgayCham { get; set; }

    public DateTime? GioVao { get; set; }   //  Giờ chấm công vào
    public DateTime? GioRa { get; set; }    //  Giờ chấm công ra

    public double? SoGioLam { get; set; }   //  Số giờ làm (tự tính)
    public double? SoCong { get; set; }     //  Số công (0 hoặc 1)

    public string TrangThai { get; set; }   // "Có mặt", "Vắng mặt", "Nghỉ phép"
    public string? GhiChu { get; set; }
}