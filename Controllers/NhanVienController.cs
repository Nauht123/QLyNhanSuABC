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
    public IActionResult Create(NhanVien nv)
    {
        if (ModelState.IsValid)
        {
            _context.NhanViens.Add(nv);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        
        ViewBag.PhongBans = _context.PhongBans.ToList();
        ViewBag.ChucVus = _context.ChucVus.ToList();

        return View(nv); 
    }
}