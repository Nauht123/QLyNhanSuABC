using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLyNhanSuABC.Models;

namespace QLyNhanSuABC.Controllers;

public class LuongController : BaseController
{
    private readonly AppDbContext _context;

    public LuongController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index(int? thang, int? nam)
    {
        var role = HttpContext.Session.GetString("Role");
        var maNV = HttpContext.Session.GetInt32("MaNV");

        thang ??= DateTime.Now.Month;
        nam ??= DateTime.Now.Year;

        ViewBag.Thang = thang;
        ViewBag.Nam = nam;

        IQueryable<Luong> query = _context.Luongs
            .Include(x => x.NhanVien)
                .ThenInclude(x => x.PhongBan)
            .Include(x => x.NhanVien)
                .ThenInclude(x => x.ChucVu);

        // Nhân viên chỉ xem lương của mình
        if (role == "NhanVien")
            query = query.Where(x => x.MaNV == maNV);

        var list = query
            .Where(x => x.Thang == thang && x.Nam == nam)
            .ToList();

        return View(list);
    }

    public IActionResult Create()
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "QuanLy")
            return RedirectToAction("Index");

        ViewBag.NhanViens = _context.NhanViens.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Create(Luong luong)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "QuanLy")
            return RedirectToAction("Index");

        // ✅ Ràng buộc: Chỉ tính lương cho NV có hợp đồng đang hiệu lực
        if (!_context.HopDongs.Any(x =>
            x.MaNV == luong.MaNV &&
            x.TrangThai == "Đang hiệu lực"))
        {
            TempData["Error"] = "Nhân viên này chưa có hợp đồng đang hiệu lực!";
            ViewBag.NhanViens = _context.NhanViens.ToList();
            return View(luong);
        }

        if (_context.Luongs.Any(x =>
            x.MaNV == luong.MaNV &&
            x.Thang == luong.Thang &&
            x.Nam == luong.Nam))
        {
            TempData["Error"] = "Nhân viên này đã có lương tháng này rồi!";
            ViewBag.NhanViens = _context.NhanViens.ToList();
            return View(luong);
        }

        luong.TongLuong = luong.LuongCoBan + luong.PhuCap - luong.KhauTru;
        _context.Luongs.Add(luong);
        _context.SaveChanges();
        TempData["Success"] = "Thêm lương thành công!";
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "QuanLy")
            return RedirectToAction("Index");

        var luong = _context.Luongs.Find(id);
        if (luong == null) return NotFound();

        ViewBag.NhanViens = _context.NhanViens.ToList();
        return View(luong);
    }

    [HttpPost]
    public IActionResult Edit(Luong luong)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "QuanLy")
            return RedirectToAction("Index");

        // Tính lại TongLuong
        luong.TongLuong = luong.LuongCoBan + luong.PhuCap - luong.KhauTru;

        _context.Luongs.Update(luong);
        _context.SaveChanges();
        TempData["Success"] = "Cập nhật lương thành công!";
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "QuanLy")
            return RedirectToAction("Index");

        var luong = _context.Luongs.Find(id);
        if (luong == null) return NotFound();

        _context.Luongs.Remove(luong);
        _context.SaveChanges();
        TempData["Success"] = "Xóa lương thành công!";
        return RedirectToAction("Index");
    }

    //  Tính lương tự động theo số công chấm công
    [HttpPost]
    public IActionResult TinhLuongTuDong(int maNV, int thang, int nam,
                                      decimal luongCoBan, decimal phuCap, decimal khauTru)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "QuanLy")
            return RedirectToAction("Index");

        try
        {
            // ✅ Gọi SP thay vì tính thủ công
            _context.Database.ExecuteSqlRaw(
                "EXEC sp_TinhLuongThang @Thang, @Nam, @LuongCoBan",
                new Microsoft.Data.SqlClient.SqlParameter("@Thang", thang),
                new Microsoft.Data.SqlClient.SqlParameter("@Nam", nam),
                new Microsoft.Data.SqlClient.SqlParameter("@LuongCoBan", luongCoBan)
            );

            TempData["Success"] = $"Tính lương tháng {thang}/{nam} thành công!";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Lỗi: {ex.Message}";
        }

        return RedirectToAction("Index");
    }
}