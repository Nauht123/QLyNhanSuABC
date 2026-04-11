using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLyNhanSuABC.Models;

namespace QLyNhanSuABC.Controllers
{
    public class DashboardController : BaseController
    {
        private readonly AppDbContext _context;

        public DashboardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var role = Request.Cookies["Role"];
            var maNVStr = Request.Cookies["MaNV"];

            if (role == "QuanLy")
            {
                ViewBag.TongNhanVien = _context.NhanViens.Count();
                ViewBag.TongPhongBan = _context.PhongBans.Count();
                ViewBag.TongChucVu = _context.ChucVus.Count();
            }
            else if (role == "NhanVien")
            {
                if (string.IsNullOrEmpty(maNVStr))
                    return RedirectToAction("Login", "Auth");

                var maNV = int.Parse(maNVStr);
                var nv = _context.NhanViens
                    .Include(x => x.PhongBan)
                    .Include(x => x.ChucVu)
                    .FirstOrDefault(x => x.MaNV == maNV);

                if (nv == null)
                    return RedirectToAction("Login", "Auth");

                ViewBag.NhanVien = nv;
            }

            return View();
        }
    }
}