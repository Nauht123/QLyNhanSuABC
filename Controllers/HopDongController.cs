using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLyNhanSuABC.Models;

namespace QLyNhanSuABC.Controllers;

public class HopDongController : BaseController
{
    private readonly AppDbContext _context;

    public HopDongController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var role = HttpContext.Session.GetString("Role");
        var maNV = HttpContext.Session.GetInt32("MaNV");

        IQueryable<HopDong> query = _context.HopDongs
            .Include(x => x.NhanVien);

        // Nhân viên chỉ xem hợp đồng của mình
        if (role == "NhanVien")
            query = query.Where(x => x.MaNV == maNV);

        var list = query.OrderByDescending(x => x.NgayBatDau).ToList();
        return View(list);
    }

    // ✅ QuanLy tạo hợp đồng — trạng thái ban đầu là "Chờ ký"
    public IActionResult Create()
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "QuanLy")
            return RedirectToAction("Index");

        ViewBag.NhanViens = _context.NhanViens.ToList();
        return View();
    }

    [HttpPost]
    public IActionResult Create(HopDong hd)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "QuanLy")
            return RedirectToAction("Index");

        // Ràng buộc: Đã có hợp đồng đang hiệu lực hoặc chờ ký
        if (_context.HopDongs.Any(x =>
            x.MaNV == hd.MaNV &&
            (x.TrangThai == "Đang hiệu lực" || x.TrangThai == "Chờ ký" || x.TrangThai == "Nhân viên đã ký")))
        {
            TempData["Error"] = "Nhân viên này đã có hợp đồng đang hiệu lực hoặc chờ ký!";
            ViewBag.NhanViens = _context.NhanViens.ToList();
            return View(hd);
        }

        // Ràng buộc: Ngày kết thúc phải sau ngày bắt đầu
        if (hd.NgayKetThuc.HasValue && hd.NgayKetThuc <= hd.NgayBatDau)
        {
            TempData["Error"] = "Ngày kết thúc phải sau ngày bắt đầu!";
            ViewBag.NhanViens = _context.NhanViens.ToList();
            return View(hd);
        }

        // ✅ Trạng thái ban đầu: Chờ ký
        hd.TrangThai = "Chờ ký";
        hd.NhanVienDaKy = false;
        hd.QuanLyDaKy = false;
        hd.NguoiCapNhat = HttpContext.Session.GetString("TenDangNhap");
        hd.NgayCapNhat = DateTime.Now;

        _context.HopDongs.Add(hd);
        _context.SaveChanges();
        TempData["Success"] = "Tạo hợp đồng thành công! Đang chờ 2 bên ký xác nhận.";
        return RedirectToAction("Index");
    }

    // ✅ Nhân viên ký hợp đồng
    [HttpPost]
    public IActionResult KyHopDong(int id)
    {
        var role = HttpContext.Session.GetString("Role");
        var maNV = HttpContext.Session.GetInt32("MaNV");
        var tenDangNhap = HttpContext.Session.GetString("TenDangNhap");

        var hd = _context.HopDongs.Find(id);
        if (hd == null) return NotFound();

        // Ràng buộc: Chỉ ký hợp đồng đang chờ ký
        if (hd.TrangThai == "Đang hiệu lực")
        {
            TempData["Error"] = "Hợp đồng này đã có hiệu lực rồi!";
            return RedirectToAction("Index");
        }

        if (hd.TrangThai == "Đã chấm dứt")
        {
            TempData["Error"] = "Không thể ký hợp đồng đã chấm dứt!";
            return RedirectToAction("Index");
        }

        if (role == "NhanVien")
        {
            // Ràng buộc: Nhân viên chỉ ký hợp đồng của mình
            if (hd.MaNV != maNV)
            {
                TempData["Error"] = "Bạn không có quyền ký hợp đồng này!";
                return RedirectToAction("Index");
            }

            // Ràng buộc: Không ký 2 lần
            if (hd.NhanVienDaKy)
            {
                TempData["Error"] = "Bạn đã ký hợp đồng này rồi!";
                return RedirectToAction("Index");
            }

            hd.NhanVienDaKy = true;
            hd.NgayNhanVienKy = DateTime.Now;
            hd.TrangThai = hd.QuanLyDaKy ? "Đang hiệu lực" : "Nhân viên đã ký";
        }
        else if (role == "QuanLy")
        {
            // Ràng buộc: Không ký 2 lần
            if (hd.QuanLyDaKy)
            {
                TempData["Error"] = "Quản lý đã ký hợp đồng này rồi!";
                return RedirectToAction("Index");
            }

            hd.QuanLyDaKy = true;
            hd.NgayQuanLyKy = DateTime.Now;
            hd.NguoiKyQuanLy = tenDangNhap;
            hd.TrangThai = hd.NhanVienDaKy ? "Đang hiệu lực" : "Chờ ký";
        }

        // ✅ Nếu cả 2 đã ký → Hợp đồng có hiệu lực
        if (hd.NhanVienDaKy && hd.QuanLyDaKy)
        {
            hd.TrangThai = "Đang hiệu lực";
            TempData["Success"] = "✅ Cả 2 bên đã ký! Hợp đồng chính thức có hiệu lực!";
        }
        else
        {
            TempData["Success"] = "Đã ký thành công! Đang chờ bên còn lại ký xác nhận.";
        }

        hd.NguoiCapNhat = tenDangNhap;
        hd.NgayCapNhat = DateTime.Now;

        _context.HopDongs.Update(hd);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    // ✅ Gia hạn hợp đồng
    public IActionResult GiaHan(int id)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "QuanLy")
            return RedirectToAction("Index");

        var hd = _context.HopDongs.Find(id);
        if (hd == null) return NotFound();

        if (hd.TrangThai == "Đã chấm dứt")
        {
            TempData["Error"] = "Không thể gia hạn hợp đồng đã chấm dứt!";
            return RedirectToAction("Index");
        }

        return View(hd);
    }

    [HttpPost]
    public IActionResult GiaHan(int id, DateTime ngayKetThucMoi, string? ghiChu)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "QuanLy")
            return RedirectToAction("Index");

        var hd = _context.HopDongs.Find(id);
        if (hd == null) return NotFound();

        if (hd.NgayKetThuc.HasValue && ngayKetThucMoi <= hd.NgayKetThuc)
        {
            TempData["Error"] = "Ngày gia hạn phải sau ngày kết thúc hiện tại!";
            return RedirectToAction("GiaHan", new { id });
        }

        if (ngayKetThucMoi <= DateTime.Today)
        {
            TempData["Error"] = "Ngày gia hạn phải sau ngày hôm nay!";
            return RedirectToAction("GiaHan", new { id });
        }

        // ✅ Gia hạn reset chữ ký — cần ký lại
        hd.NgayKetThuc = ngayKetThucMoi;
        hd.TrangThai = "Chờ ký";
        hd.NhanVienDaKy = false;
        hd.QuanLyDaKy = false;
        hd.NgayNhanVienKy = null;
        hd.NgayQuanLyKy = null;
        hd.GhiChu = $"Gia hạn đến {ngayKetThucMoi:dd/MM/yyyy}. {ghiChu}";
        hd.NguoiCapNhat = HttpContext.Session.GetString("TenDangNhap");
        hd.NgayCapNhat = DateTime.Now;

        _context.HopDongs.Update(hd);
        _context.SaveChanges();
        TempData["Success"] = "Gia hạn thành công! Cần 2 bên ký lại để có hiệu lực.";
        return RedirectToAction("Index");
    }

    //  Chấm dứt hợp đồng
    public IActionResult ChamDut(int id)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "QuanLy")
            return RedirectToAction("Index");

        var hd = _context.HopDongs
            .Include(x => x.NhanVien)
            .FirstOrDefault(x => x.MaHD == id);

        if (hd == null) return NotFound();

        if (hd.TrangThai == "Đã chấm dứt")
        {
            TempData["Error"] = "Hợp đồng này đã được chấm dứt!";
            return RedirectToAction("Index");
        }

        return View(hd);
    }

    [HttpPost]
    public IActionResult ChamDut(int id, string lyDo)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "QuanLy")
            return RedirectToAction("Index");

        var hd = _context.HopDongs
            .Include(x => x.NhanVien)
            .FirstOrDefault(x => x.MaHD == id);

        if (hd == null) return NotFound();

        //  Ràng buộc: Chưa trả lương tháng này thì không được chấm dứt
        var thang = DateTime.Now.Month;
        var nam = DateTime.Now.Year;
        var chuaCoLuong = !_context.Luongs.Any(x =>
            x.MaNV == hd.MaNV &&
            x.Thang == thang &&
            x.Nam == nam);

        if (chuaCoLuong)
        {
            TempData["Error"] = $"Không thể chấm dứt! Nhân viên chưa được thanh toán " +
                                $"lương tháng {thang}/{nam}. Vui lòng tính lương trước!";
            return RedirectToAction("Index");
        }

        if (string.IsNullOrWhiteSpace(lyDo))
        {
            TempData["Error"] = "Vui lòng nhập lý do chấm dứt!";
            return RedirectToAction("ChamDut", new { id });
        }

        hd.TrangThai = "Đã chấm dứt";
        hd.NgayKetThuc = DateTime.Today;
        hd.GhiChu = $"Lý do chấm dứt: {lyDo}";
        hd.NguoiCapNhat = HttpContext.Session.GetString("TenDangNhap");
        hd.NgayCapNhat = DateTime.Now;

        _context.HopDongs.Update(hd);
        _context.SaveChanges();
        TempData["Success"] = "Đã chấm dứt hợp đồng thành công!";
        return RedirectToAction("Index");
    }

    public IActionResult Details(int id)
    {
        var role = HttpContext.Session.GetString("Role");
        var maNV = HttpContext.Session.GetInt32("MaNV");

        var hd = _context.HopDongs
            .Include(x => x.NhanVien)
            .FirstOrDefault(x => x.MaHD == id);

        if (hd == null) return NotFound();

        if (role == "NhanVien" && hd.MaNV != maNV)
            return RedirectToAction("Index");

        return View(hd);
    }
}