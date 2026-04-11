using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLyNhanSuABC.Models;

namespace QLyNhanSuABC.Controllers;

public class ChamCongController : BaseController
{
    private readonly AppDbContext _context;

    public ChamCongController(AppDbContext context)
    {
        _context = context;
    }

    // Thêm tham số searchName
    public IActionResult Index(int? thang, int? nam, string? searchName)
    {
        var role = Request.Cookies["Role"];
        var maNV = int.Parse(Request.Cookies["MaNV"] ?? "0");

        thang ??= DateTime.Now.Month;
        nam ??= DateTime.Now.Year;

        ViewBag.Thang = thang;
        ViewBag.Nam = nam;
        ViewBag.SearchName = searchName; // Lưu lại từ khóa để hiển thị trên View

        IQueryable<ChamCong> query = _context.ChamCongs
            .Include(x => x.NhanVien);

        if (role == "NhanVien")
        {
            query = query.Where(x => x.MaNV == maNV);
        }
        else if (role == "QuanLy" && !string.IsNullOrEmpty(searchName))
        {
            // 🔍 Thêm điều kiện lọc theo tên nhân viên nếu là quản lý và có nhập từ khóa
            query = query.Where(x => x.NhanVien.HoTen.Contains(searchName));
        }

        var list = query
            .Where(x => x.NgayCham.Month == thang && x.NgayCham.Year == nam)
            .OrderByDescending(x => x.NgayCham)
            .ToList();

        // Kiểm tra trạng thái hôm nay của nhân viên
        if (role == "NhanVien")
        {
            var chamHomNay = _context.ChamCongs.FirstOrDefault(x =>
                x.MaNV == maNV &&
                x.NgayCham.Date == DateTime.Today);
            ViewBag.ChamHomNay = chamHomNay;
        }

        // Tổng công tháng
        ViewBag.TongCong = list.Sum(x => x.SoCong ?? 0);

        return View(list);
    }

    //  Nhân viên chấm công VÀO
    // ✅ Trigger tự xử lý vào/ra — chỉ cần INSERT GioVao
    [HttpPost]
    public IActionResult ChamVao()
    {
        // Read MaNV from cookie (consistent with login)
        var maNVStr = Request.Cookies["MaNV"];
        if (string.IsNullOrEmpty(maNVStr) || !int.TryParse(maNVStr, out var maNV))
            return RedirectToAction("Login", "Auth");

        // Kiểm tra hợp đồng
        if (!_context.HopDongs.Any(x =>
            x.MaNV == maNV && x.TrangThai == "Đang hiệu lực"))
        {
            TempData["Error"] = "Bạn chưa có hợp đồng đang hiệu lực!";
            return RedirectToAction("Index");
        }

        try
        {
            // ✅ Trigger trg_CapNhatGioRa tự xử lý vào/ra
            _context.Database.ExecuteSqlRaw(
                "INSERT INTO ChamCongs (MaNV, NgayCham, GioVao, TrangThai, SoCong, SoGioLam) " +
                "VALUES (@MaNV, @NgayCham, @GioVao, N'Có mặt', 0, 0)",
                new Microsoft.Data.SqlClient.SqlParameter("@MaNV", maNV),
                new Microsoft.Data.SqlClient.SqlParameter("@NgayCham", DateTime.Now),
                new Microsoft.Data.SqlClient.SqlParameter("@GioVao", DateTime.Now)
            );

            TempData["Success"] = $"Chấm công lúc {DateTime.Now:HH:mm} thành công!";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Lỗi: {ex.Message}";
        }

        return RedirectToAction("Index");
    }

    // ✅ Chấm ra — cũng INSERT, trigger tự nhận biết và UPDATE
    [HttpPost]
    public IActionResult ChamRa()
    {
        var maNVStr = Request.Cookies["MaNV"];
        if (string.IsNullOrEmpty(maNVStr) || !int.TryParse(maNVStr, out var maNV))
            return RedirectToAction("Login", "Auth");

        var cc = _context.ChamCongs.FirstOrDefault(x =>
            x.MaNV == maNV && x.NgayCham.Date == DateTime.Today);

        if (cc == null)
        {
            TempData["Error"] = "Bạn chưa chấm công vào hôm nay!";
            return RedirectToAction("Index");
        }

        if (cc.GioRa != null)
        {
            TempData["Error"] = "Bạn đã chấm công ra hôm nay rồi!";
            return RedirectToAction("Index");
        }

        try
        {
            // ✅ INSERT lần 2 → Trigger nhận biết đã có bản ghi → tự UPDATE GioRa
            _context.Database.ExecuteSqlRaw(
                "INSERT INTO ChamCongs (MaNV, NgayCham, GioVao, TrangThai, SoCong, SoGioLam) " +
                "VALUES (@MaNV, @NgayCham, @GioVao, N'Có mặt', 0, 0)",
                new Microsoft.Data.SqlClient.SqlParameter("@MaNV", maNV),
                new Microsoft.Data.SqlClient.SqlParameter("@NgayCham", DateTime.Now),
                new Microsoft.Data.SqlClient.SqlParameter("@GioVao", DateTime.Now)
            );

            // Reload để lấy kết quả sau trigger
            _context.Entry(cc).Reload();
            TempData["Success"] = $"Chấm công ra lúc {DateTime.Now:HH:mm}. " +
                                  $"Số giờ: {cc.SoGioLam:F1}h - Công: {cc.SoCong}";
        }
        catch (Exception ex)
        {
            TempData["Error"] = $"Lỗi: {ex.Message}";
        }

        return RedirectToAction("Index");
    }

    //  Quản lý sửa chấm công
    public IActionResult Edit(int id)
    {
        var role = Request.Cookies["Role"];
        if (role != "QuanLy")
            return RedirectToAction("Index");

        var cc = _context.ChamCongs.Find(id);
        if (cc == null) return NotFound();

        ViewBag.NhanViens = _context.NhanViens.ToList();
        return View(cc);
    }

    [HttpPost]
    public IActionResult Edit(ChamCong cc)
    {
        var role = Request.Cookies["Role"];
        if (role != "QuanLy")
            return RedirectToAction("Index");

        if (cc.GioVao != null && cc.GioRa != null)
        {
            cc.SoGioLam = (cc.GioRa - cc.GioVao)?.TotalHours ?? 0;
            cc.SoCong = cc.SoGioLam >= 8 ? 1 : Math.Round(cc.SoGioLam.Value / 8, 2);
            cc.GhiChu = $"Vào: {cc.GioVao:HH:mm} - Ra: {cc.GioRa:HH:mm}";
        }

        _context.ChamCongs.Update(cc);
        _context.SaveChanges();
        TempData["Success"] = "Cập nhật chấm công thành công!";
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var role = Request.Cookies["Role"];
        if (role != "QuanLy")
            return RedirectToAction("Index");

        var cc = _context.ChamCongs.Find(id);
        if (cc == null) return NotFound();

        _context.ChamCongs.Remove(cc);
        _context.SaveChanges();
        TempData["Success"] = "Xóa chấm công thành công!";
        return RedirectToAction("Index");
    }
    // Action hiển thị Thống kê công dùng SQL Function
    public IActionResult ThongKe(int? thang, int? nam)
    {
        var role = Request.Cookies["Role"];
        if (role != "QuanLy") return RedirectToAction("Index", "Dashboard");

        int t = thang ?? DateTime.Now.Month;
        int n = nam ?? DateTime.Now.Year;

        ViewBag.Thang = t;
        ViewBag.Nam = n;

        // BÍ QUYẾT LÀ Ở ĐÂY: Dùng LINQ gọi trực tiếp AppDbContext.TinhTongSoCong
        // EF Core sẽ tự động ném cái hàm này xuống SQL Server để chạy
        var thongKe = _context.NhanViens
            .Select(nv => new ThongKeCongViewModel
            {
                MaNV = nv.MaNV,
                HoTen = nv.HoTen,
                PhongBan = nv.PhongBan.TenPB,
                // Gọi SQL Function
                TongCong = AppDbContext.TinhTongSoCong(nv.MaNV, t, n)
            })
            .OrderByDescending(x => x.TongCong) // Xếp ai nhiều công lên đầu
            .ToList();

        return View(thongKe);
    }
}