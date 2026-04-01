using Microsoft.EntityFrameworkCore;
using QLyNhanSuABC.Models;

Console.OutputEncoding = System.Text.Encoding.UTF8;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
"Server=(localdb)\\MSSQLLocalDB;Database=HRM_DB;Trusted_Connection=True;TrustServerCertificate=True"));

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    
    if (!db.PhongBans.Any())
    {
        db.PhongBans.AddRange(
            new PhongBan { TenPB = "Phòng Kỹ thuật" },
            new PhongBan { TenPB = "Phòng Kinh doanh" },
            new PhongBan { TenPB = "Phòng Nhân sự" },
            new PhongBan { TenPB = "Phòng Kế toán" }
        );
        db.SaveChanges();
    }

   
    if (!db.ChucVus.Any())
    {
        db.ChucVus.AddRange(
            new ChucVu { TenCV = "Giám đốc" },
            new ChucVu { TenCV = "Trưởng phòng" },
            new ChucVu { TenCV = "Nhân viên" },
            new ChucVu { TenCV = "Thực tập sinh" },
            new ChucVu { TenCV = "Quản lý"}
        );
        db.SaveChanges();
    }

    if (!db.NhanViens.Any())
    {
        db.NhanViens.AddRange(
            new NhanVien
            {
                HoTen = "Nguyễn Văn A",
                NgaySinh = new DateTime(1990, 1, 1),
                GioiTinh = "Nam",
                SDT = "0901234567",
                Email = "nva@company.com",
                MaPB = 1,
                MaCV = 3
            },
            new NhanVien
            {
                HoTen = "Trần Thị B",
                NgaySinh = new DateTime(1995, 5, 15),
                GioiTinh = "Nữ",
                SDT = "0912345678",
                Email = "ttb@company.com",
                MaPB = 2,
                MaCV = 3
            },
            new NhanVien
            {
                HoTen = "Lê Văn C",
                NgaySinh = new DateTime(1988, 8, 20),
                GioiTinh = "Nam",
                SDT = "0923456789",
                Email = "lvc@company.com",
                MaPB = 3,
                MaCV = 2
            }
        );
        db.SaveChanges();
    }

   
    if (!db.Luongs.Any())
    {
        db.Luongs.AddRange(
            new Luong
            {
                MaNV = 1,
                Thang = 3,
                Nam = 2026,
                LuongCoBan = 10000000,
                PhuCap = 500000,
                KhauTru = 0,
                TongLuong = 10500000
            },
            new Luong
            {
                MaNV = 2,
                Thang = 3,
                Nam = 2026,
                LuongCoBan = 9000000,
                PhuCap = 500000,
                KhauTru = 0,
                TongLuong = 9500000
            },
            new Luong
            {
                MaNV = 3,
                Thang = 3,
                Nam = 2026,
                LuongCoBan = 12000000,
                PhuCap = 1000000,
                KhauTru = 0,
                TongLuong = 13000000
            }
        );
        db.SaveChanges();
    }

    
    if (!db.TaiKhoans.Any())
    {
        db.TaiKhoans.AddRange(
            new TaiKhoan
            {
                TenDangNhap = "admin",
                MatKhau = "admin123",
                Role = "QuanLy"
            },
            new TaiKhoan
            {
                TenDangNhap = "nhanvien1",
                MatKhau = "nv123",
                Role = "NhanVien",
                MaNV = 1
            },
            new TaiKhoan
            {
                TenDangNhap = "nhanvien2",
                MatKhau = "nv123",
                Role = "NhanVien",
                MaNV = 2
            }
        );
        db.SaveChanges();
    }
}
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}"); 

app.Run();