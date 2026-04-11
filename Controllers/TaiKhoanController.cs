using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLyNhanSuABC.Models;

namespace QLyNhanSuABC.Controllers;

public class TaiKhoanController : BaseController
{
    private readonly AppDbContext _context;

    public TaiKhoanController(AppDbContext context)
    {
        _context = context;
    }

    // 1. Xem danh sách tất cả tài khoản (Có kèm bộ lọc)
    public IActionResult Index(string? searchName, int? maCV)
    {
        var role = Request.Cookies["Role"];
        if (role != "QuanLy")
        {
            TempData["Error"] = "Bạn không có quyền truy cập trang này!";
            return RedirectToAction("Index", "Dashboard");
        }

        // Lưu lại giá trị lọc để hiển thị lên View
        ViewBag.SearchName = searchName;
        ViewBag.MaCV = maCV;

        // Lấy danh sách chức vụ để đổ vào thẻ <select>
        ViewBag.ChucVus = _context.ChucVus.ToList();

        // Khởi tạo truy vấn: Lấy Tài khoản -> Include Nhân viên -> Include Phòng Ban & Chức vụ
        IQueryable<TaiKhoan> query = _context.TaiKhoans
            .Include(t => t.NhanVien)
                .ThenInclude(nv => nv.PhongBan)
            .Include(t => t.NhanVien)
                .ThenInclude(nv => nv.ChucVu);

        // 🔍 Lọc theo tên (Tìm cả trong Tên Đăng Nhập HOẶC Họ Tên Nhân Viên)
        if (!string.IsNullOrEmpty(searchName))
        {
            query = query.Where(t =>
                t.TenDangNhap.Contains(searchName) ||
                (t.NhanVien != null && t.NhanVien.HoTen.Contains(searchName)));
        }

        // 🔍 Lọc theo chức vụ
        if (maCV.HasValue && maCV > 0)
        {
            query = query.Where(t => t.NhanVien != null && t.NhanVien.MaCV == maCV.Value);
        }

        var danhSachTK = query.ToList();

        return View(danhSachTK);
    }
    // 2. Mở giao diện Cấp lại mật khẩu
    public IActionResult ResetPassword(int id)
    {
        var role = Request.Cookies["Role"];
        if (role != "QuanLy") return RedirectToAction("Index", "Dashboard");

        var tk = _context.TaiKhoans
            .Include(t => t.NhanVien)
            .FirstOrDefault(x => x.MaTK == id);

        if (tk == null) return NotFound();

        return View(tk);
    }

    // 3. Xử lý logic Đổi mật khẩu (Gọi Stored Procedure)
    [HttpPost]
    public IActionResult ResetPassword(int maTK, string matKhauMoi)
    {
        var role = Request.Cookies["Role"];
        if (role != "QuanLy") return RedirectToAction("Index", "Dashboard");

        if (string.IsNullOrWhiteSpace(matKhauMoi))
        {
            TempData["Error"] = "Vui lòng nhập mật khẩu mới!";
            return RedirectToAction("ResetPassword", new { id = maTK });
        }

        try
        {
            // Tận dụng Stored Procedure sp_DoiMatKhau đã tạo
            _context.Database.ExecuteSqlRaw(
                "EXEC sp_DoiMatKhau @MaTK, @MatKhauMoi",
                new Microsoft.Data.SqlClient.SqlParameter("@MaTK", maTK),
                new Microsoft.Data.SqlClient.SqlParameter("@MatKhauMoi", matKhauMoi)
            );

            TempData["Success"] = "Đã cấp lại mật khẩu thành công!";
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Lỗi hệ thống: " + ex.Message;
            return RedirectToAction("Index");
        }
    }
}