using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using QLyNhanSuABC.Models;
namespace QLyNhanSuABC.Controllers;

public class NhanVienController : BaseController
{
    private readonly AppDbContext _context;

    public NhanVienController(AppDbContext context)
    {
        _context = context;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        base.OnActionExecuting(context);
        if (context.Result != null) return; // đã bị redirect bởi BaseController

        if (ViewBag.Role != "QuanLy")
            context.Result = RedirectToAction("Index", "Home");
    }

    public IActionResult Index()
    {
        var list = _context.NhanViens
            .Include(x => x.PhongBan)
            .Include(x => x.ChucVu)
            .ToList();

        return View(list);
    }

    public IActionResult Create()
    {
        ViewBag.PhongBans = _context.PhongBans.ToList();
        ViewBag.ChucVus = _context.ChucVus.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Create(NhanVien nv, string tenDangNhap, string matKhau)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.PhongBans = _context.PhongBans.ToList();
            ViewBag.ChucVus = _context.ChucVus.ToList();
            return View(nv);
        }

        try
        {
            // ✅ Gọi SP thêm nhân viên + tự tạo tài khoản
            _context.Database.ExecuteSqlRaw(
                "EXEC sp_ThemNhanVienMoi @HoTen, @Email, @SDT, @MaPB, @MaCV, @TenDangNhap, @MatKhau",
                new Microsoft.Data.SqlClient.SqlParameter("@HoTen", nv.HoTen),
                new Microsoft.Data.SqlClient.SqlParameter("@Email", nv.Email ?? ""),
                new Microsoft.Data.SqlClient.SqlParameter("@SDT", nv.SDT ?? ""),
                new Microsoft.Data.SqlClient.SqlParameter("@MaPB", nv.MaPB),
                new Microsoft.Data.SqlClient.SqlParameter("@MaCV", nv.MaCV),
                new Microsoft.Data.SqlClient.SqlParameter("@TenDangNhap", tenDangNhap),
                new Microsoft.Data.SqlClient.SqlParameter("@MatKhau", matKhau)
            );

            TempData["Success"] = "Thêm nhân viên thành công!";
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Lỗi: {ex.Message}";
            ViewBag.PhongBans = _context.PhongBans.ToList();
            ViewBag.ChucVus = _context.ChucVus.ToList();
            return View(nv);
        }
    }
}