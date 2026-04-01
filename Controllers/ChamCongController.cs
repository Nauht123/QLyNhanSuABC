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

    public IActionResult Index(int? thang, int? nam)
    {
        var role = HttpContext.Session.GetString("Role");
        var maNV = HttpContext.Session.GetInt32("MaNV");

        thang ??= DateTime.Now.Month;
        nam ??= DateTime.Now.Year;

        ViewBag.Thang = thang;
        ViewBag.Nam = nam;

        IQueryable<ChamCong> query = _context.ChamCongs
            .Include(x => x.NhanVien);

        if (role == "NhanVien")
            query = query.Where(x => x.MaNV == maNV);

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
    [HttpPost]
    public IActionResult ChamVao()
    {
        var maNV = HttpContext.Session.GetInt32("MaNV");
        if (maNV == null) return RedirectToAction("Login", "Auth");

        // Kiểm tra đã chấm vào hôm nay chưa
        if (_context.ChamCongs.Any(x =>
            x.MaNV == maNV &&
            x.NgayCham.Date == DateTime.Today))
        {
            TempData["Error"] = "Bạn đã chấm công vào hôm nay rồi!";
            return RedirectToAction("Index");
        }

        var cc = new ChamCong
        {
            MaNV = maNV.Value,
            NgayCham = DateTime.Today,
            GioVao = DateTime.Now,
            TrangThai = "Có mặt",
            GhiChu = "Chấm công vào"
        };

        _context.ChamCongs.Add(cc);
        _context.SaveChanges();
        TempData["Success"] = $"Chấm công vào lúc {DateTime.Now:HH:mm} thành công!";
        return RedirectToAction("Index");
    }

    //  Nhân viên chấm công RA
    [HttpPost]
    public IActionResult ChamRa()
    {
        var maNV = HttpContext.Session.GetInt32("MaNV");
        if (maNV == null) return RedirectToAction("Login", "Auth");

        var cc = _context.ChamCongs.FirstOrDefault(x =>
            x.MaNV == maNV &&
            x.NgayCham.Date == DateTime.Today);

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

        cc.GioRa = DateTime.Now;

        //  Tính số giờ làm
        cc.SoGioLam = (cc.GioRa - cc.GioVao)?.TotalHours ?? 0;

        //  Tính công: >= 8 tiếng = 1 công, < 8 tiếng = tính theo tỉ lệ
        cc.SoCong = cc.SoGioLam >= 8 ? 1 : Math.Round(cc.SoGioLam.Value / 8, 2);
        cc.GhiChu = $"Vào: {cc.GioVao:HH:mm} - Ra: {cc.GioRa:HH:mm}";

        _context.ChamCongs.Update(cc);
        _context.SaveChanges();

        TempData["Success"] = $"Chấm công ra lúc {DateTime.Now:HH:mm}. " +
                              $"Số giờ làm: {cc.SoGioLam:F1}h - " +
                              $"Số công: {cc.SoCong}";
        return RedirectToAction("Index");
    }

    //  Quản lý sửa chấm công
    public IActionResult Edit(int id)
    {
        var role = HttpContext.Session.GetString("Role");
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
        var role = HttpContext.Session.GetString("Role");
        if (role != "QuanLy")
            return RedirectToAction("Index");

        // Tính lại số giờ và công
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

    //  Quản lý xóa chấm công
    public IActionResult Delete(int id)
    {
        var role = HttpContext.Session.GetString("Role");
        if (role != "QuanLy")
            return RedirectToAction("Index");

        var cc = _context.ChamCongs.Find(id);
        if (cc == null) return NotFound();

        _context.ChamCongs.Remove(cc);
        _context.SaveChanges();
        TempData["Success"] = "Xóa chấm công thành công!";
        return RedirectToAction("Index");
    }
}