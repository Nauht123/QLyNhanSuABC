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
    [HttpPost]
    public IActionResult Create(NhanVien nv, string tenDangNhap, string matKhau)
    {
        // ✅ Bỏ ModelState.IsValid, kiểm tra thủ công
        if (string.IsNullOrEmpty(nv.HoTen) ||
            string.IsNullOrEmpty(tenDangNhap) ||
            string.IsNullOrEmpty(matKhau))
        {
            TempData["Error"] = "Vui lòng điền đầy đủ thông tin bắt buộc!";
            ViewBag.PhongBans = _context.PhongBans.ToList();
            ViewBag.ChucVus = _context.ChucVus.ToList();
            return View(nv);
        }

        try
        {
            _context.Database.ExecuteSqlRaw(
    // Đã thêm @NgaySinh và @GioiTinh vào câu lệnh EXEC
    "EXEC sp_ThemNhanVienMoi @HoTen, @Email, @SDT, @MaPB, @MaCV, @TenDangNhap, @MatKhau, @NgaySinh, @GioiTinh",

    new Microsoft.Data.SqlClient.SqlParameter("@HoTen", nv.HoTen),
    new Microsoft.Data.SqlClient.SqlParameter("@Email", (object?)nv.Email ?? DBNull.Value),
    new Microsoft.Data.SqlClient.SqlParameter("@SDT", (object?)nv.SDT ?? DBNull.Value),
    new Microsoft.Data.SqlClient.SqlParameter("@MaPB", nv.MaPB),
    new Microsoft.Data.SqlClient.SqlParameter("@MaCV", nv.MaCV),
    new Microsoft.Data.SqlClient.SqlParameter("@TenDangNhap", tenDangNhap),
    new Microsoft.Data.SqlClient.SqlParameter("@MatKhau", matKhau),

    // TRUYỀN DỮ LIỆU TỪ FORM XUỐNG DATABASE Ở ĐÂY 👇
    new Microsoft.Data.SqlClient.SqlParameter("@NgaySinh", nv.NgaySinh),
    new Microsoft.Data.SqlClient.SqlParameter("@GioiTinh", nv.GioiTinh)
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
    public IActionResult Edit(int id)
    {
        var nv = _context.NhanViens.Find(id);
        if (nv == null) return NotFound();

        ViewBag.PhongBans = _context.PhongBans.ToList();
        ViewBag.ChucVus = _context.ChucVus.ToList();
        return View(nv);
    }

    [HttpPost]
    public IActionResult Edit(NhanVien nv)
    {
        try
        {
            _context.NhanViens.Update(nv);
            _context.SaveChanges();
            TempData["Success"] = "Cập nhật nhân viên thành công!";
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

    public IActionResult Delete(int id)
    {
        try
        {
            //  Trigger trg_KiemTraXoaNhanVien tự kiểm tra hợp đồng
            _context.Database.ExecuteSqlRaw(
                "DELETE FROM NhanViens WHERE MaNV = @MaNV",
                new Microsoft.Data.SqlClient.SqlParameter("@MaNV", id)
            );
            TempData["Success"] = "Xóa nhân viên thành công!";
        }
        catch (Exception ex)
        {
            //  Trigger báo lỗi sẽ hiện ở đây
            TempData["Error"] = ex.Message.Contains("Không thể xóa")
                ? "Không thể xóa nhân viên đang có hợp đồng hiệu lực!"
                : $"Lỗi: {ex.Message}";
        }

        return RedirectToAction("Index");
    }
}