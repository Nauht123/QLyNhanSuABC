using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLyNhanSuABC.Controllers;

public class DashboardController : BaseController
{
    private readonly AppDbContext _context;

    public DashboardController(AppDbContext context)
    {
        _context = context;
    }

    // Không cần override OnActionExecuting nữa
    public IActionResult Index()
    {
        var role = HttpContext.Session.GetString("Role");

        if (role == "QuanLy")
        {
            ViewBag.TongNhanVien = _context.NhanViens.Count();
            ViewBag.TongPhongBan = _context.PhongBans.Count();
            ViewBag.TongChucVu = _context.ChucVus.Count();
        }
        else if (role == "NhanVien")
        {
            var maNV = HttpContext.Session.GetInt32("MaNV");
            if (maNV == null) return RedirectToAction("Login", "Auth");

            var nv = _context.NhanViens
                .Include(x => x.PhongBan)
                .Include(x => x.ChucVu)
                .FirstOrDefault(x => x.MaNV == maNV);

            if (nv == null) return RedirectToAction("Login", "Auth");

            ViewBag.NhanVien = nv;
        }

        return View();
    }
}