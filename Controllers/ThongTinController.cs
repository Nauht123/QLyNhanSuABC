using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLyNhanSuABC.Models;

namespace QLyNhanSuABC.Controllers;

public class ThongTinController : BaseController
{
    private readonly AppDbContext _context;

    public ThongTinController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var maNVStr = Request.Cookies["MaNV"];
        if (string.IsNullOrEmpty(maNVStr))
            return RedirectToAction("Login", "Auth");

        var maNV = int.Parse(maNVStr);
        var nv = _context.NhanViens
            .Include(x => x.PhongBan)
            .Include(x => x.ChucVu)
            .FirstOrDefault(x => x.MaNV == maNV);

        if (nv == null)
            return RedirectToAction("Login", "Auth");

        return View(nv);
    }
}