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
}