using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using QLyNhanSuABC.Models;

namespace QLyNhanSuABC.Controllers;

public class PhongBanController : BaseController
{
    private readonly AppDbContext _context;

    public PhongBanController(AppDbContext context)
    {
        _context = context;
    }

    public override void OnActionExecuting(ActionExecutingContext context)
    {
        base.OnActionExecuting(context);
        if (context.Result != null) return;

        if (ViewBag.Role != "QuanLy")
            context.Result = RedirectToAction("Index", "Dashboard");
    }

    // Danh sách
    public IActionResult Index()
    {
        var list = _context.PhongBans.ToList();

        // Đếm số nhân viên mỗi phòng ban
        var soNV = _context.NhanViens
            .GroupBy(x => x.MaPB)
            .ToDictionary(g => g.Key, g => g.Count());

        ViewBag.SoNhanVien = soNV;
        return View(list);
    }

    // Thêm
    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(PhongBan pb)
    {
        if (ModelState.IsValid)
        {
            _context.PhongBans.Add(pb);
            _context.SaveChanges();
            TempData["Success"] = "Thêm phòng ban thành công!";
            return RedirectToAction("Index");
        }
        return View(pb);
    }

    // Sửa
    public IActionResult Edit(int id)
    {
        var pb = _context.PhongBans.Find(id);
        if (pb == null) return NotFound();
        return View(pb);
    }

    [HttpPost]
    public IActionResult Edit(PhongBan pb)
    {
        if (ModelState.IsValid)
        {
            _context.PhongBans.Update(pb);
            _context.SaveChanges();
            TempData["Success"] = "Cập nhật phòng ban thành công!";
            return RedirectToAction("Index");
        }
        return View(pb);
    }

    // Xóa
    public IActionResult Delete(int id)
    {
        var pb = _context.PhongBans.Find(id);
        if (pb == null) return NotFound();

        // Kiểm tra còn nhân viên không
        if (_context.NhanViens.Any(x => x.MaPB == id))
        {
            TempData["Error"] = "Không thể xóa phòng ban còn nhân viên!";
            return RedirectToAction("Index");
        }

        _context.PhongBans.Remove(pb);
        _context.SaveChanges();
        TempData["Success"] = "Xóa phòng ban thành công!";
        return RedirectToAction("Index");
    }
}