using System.ComponentModel.DataAnnotations;
namespace QLyNhanSuABC.Models;

public class PhongBan
{
    [Key]
    public int MaPB { get; set; }

    [Required]
    public string TenPB { get; set; }

    public List<NhanVien> NhanViens { get; set; }
}