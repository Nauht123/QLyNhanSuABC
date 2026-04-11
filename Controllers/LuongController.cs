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
        var role = Request.Cookies["Role"];
        var maNV = int.Parse(Request.Cookies["MaNV"] ?? "0");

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

    [HttpPost]
    public IActionResult TinhLuongTatCa()
    {
        var role = Request.Cookies["Role"];
        if (role != "QuanLy")
            return RedirectToAction("Index");

        var thang = DateTime.Now.Month;
        var nam = DateTime.Now.Year;

        try
        {
            _context.Database.ExecuteSqlRaw(
                "EXEC sp_TinhLuongThang @Thang, @Nam, @LuongCoBan",
                new Microsoft.Data.SqlClient.SqlParameter("@Thang", thang),
                new Microsoft.Data.SqlClient.SqlParameter("@Nam", nam),
                new Microsoft.Data.SqlClient.SqlParameter("@LuongCoBan", 10000000m)
            );

            // ✅ Đếm số bản ghi vừa tạo để xác nhận
            var soNV = _context.Luongs
                .Count(x => x.Thang == thang && x.Nam == nam);

            TempData["Success"] = soNV > 0
                ? $"Đã tính lương tháng {thang}/{nam} cho {soNV} nhân viên!"
                : $"Không có nhân viên nào đủ điều kiện tính lương! " +
                  $"(Cần có hợp đồng đang hiệu lực và đã chấm công)";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Lỗi SP: {ex.Message}";
        }

        return RedirectToAction("Index", new { thang, nam });
    }
    public IActionResult Edit(int id)
    {
        var role = Request.Cookies["Role"];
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
        var role = Request.Cookies["Role"];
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
        var role = Request.Cookies["Role"];
        if (role != "QuanLy")
            return RedirectToAction("Index");

        var luong = _context.Luongs.Find(id);
        if (luong == null) return NotFound();

        _context.Luongs.Remove(luong);
        _context.SaveChanges();
        TempData["Success"] = "Xóa lương thành công!";
        return RedirectToAction("Index");
    }
    public IActionResult XemBangLuong(int thang, int nam)
    {
        // Lấy dữ liệu từ View lên cực kỳ ngắn gọn
        var danhSachLuong = _context.ViewChiTietLuongs
            .Where(x => x.Thang == thang && x.Nam == nam)
            .OrderBy(x => x.PhongBan) // Sắp xếp theo phòng ban
            .ToList();

        return View(danhSachLuong);
    }

}