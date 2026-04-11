using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using QLyNhanSuABC.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
    : base(options) { }

    public DbSet<NhanVien> NhanViens { get; set; }
    public DbSet<PhongBan> PhongBans { get; set; }
    public DbSet<ChucVu> ChucVus { get; set; }
    public DbSet<Luong> Luongs { get; set; }
    public DbSet<TaiKhoan> TaiKhoans { get; set; }
    public DbSet<ChamCong> ChamCongs { get; set; }
    public DbSet<HopDong> HopDongs { get; set; }
    public DbSet<ChiTietLuongViewModel> ViewChiTietLuongs { get; set; }

    // Khai báo Function tính công
    [DbFunction("fn_TinhTongSoCong", "dbo")]
    public static double TinhTongSoCong(int maNV, int thang, int nam)
    {
        // Thân hàm C# này sẽ không bao giờ chạy, 
        // EF Core chỉ mượn cái vỏ này để dịch sang câu lệnh SQL
        throw new NotSupportedException();
    }

    // Thêm hàm này để xử lý lỗi OUTPUT clause khi dùng chung với Trigger
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Khai báo bảng NhanViens có 2 Trigger
        modelBuilder.Entity<NhanVien>().ToTable(tb => {
            tb.HasTrigger("trg_KiemTraTuoiNhanVien");
            tb.HasTrigger("trg_KiemTraSoDienThoai"); // Khai báo thêm dòng này!
        });

        // Các bảng khác giữ nguyên...
        modelBuilder.Entity<HopDong>().ToTable(tb => tb.HasTrigger("trg_KiemTraNgayHopDong"));
        modelBuilder.Entity<ChamCong>().ToTable(tb => tb.HasTrigger("trg_TinhGioVaCong"));
        modelBuilder.Entity<PhongBan>().ToTable(tb => tb.HasTrigger("trg_NganXoaPhongBan"));

        // Khai báo View
        modelBuilder.Entity<ChiTietLuongViewModel>()
            .HasNoKey()
            .ToView("v_ChiTietLuongNhanVien");
    }

}