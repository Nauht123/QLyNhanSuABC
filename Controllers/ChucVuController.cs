using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using QLyNhanSuABC.Models;

namespace QLyNhanSuABC.Controllers;

public class ChucVuController : BaseController
{
    private readonly AppDbContext _context;

    public ChucVuController(AppDbContext context)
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

    public IActionResult Index()
    {
        var list = _context.ChucVus.ToList();

        // Đếm số nhân viên mỗi chức vụ
        var soNV = _context.NhanViens
            .GroupBy(x => x.MaCV)
            .ToDictionary(g => g.Key, g => g.Count());

        ViewBag.SoNhanVien = soNV;
        return View(list);
    }

    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(ChucVu cv)
    {
        if (ModelState.IsValid)
        {
            _context.ChucVus.Add(cv);
            _context.SaveChanges();
            TempData["Success"] = "Thêm chức vụ thành công!";
            return RedirectToAction("Index");
        }
        return View(cv);
    }

    public IActionResult Edit(int id)
    {
        var cv = _context.ChucVus.Find(id);
        if (cv == null) return NotFound();
        return View(cv);
    }

    [HttpPost]
    public IActionResult Edit(ChucVu cv)
    {
        if (ModelState.IsValid)
        {
            _context.ChucVus.Update(cv);
            _context.SaveChanges();
            TempData["Success"] = "Cập nhật chức vụ thành công!";
            return RedirectToAction("Index");
        }
        return View(cv);
    }

    public IActionResult Delete(int id)
    {
        var cv = _context.ChucVus.Find(id);
        if (cv == null) return NotFound();

        // Kiểm tra còn nhân viên không
        if (_context.NhanViens.Any(x => x.MaCV == id))
        {
            TempData["Error"] = "Không thể xóa chức vụ còn nhân viên!";
            return RedirectToAction("Index");
        }

        _context.ChucVus.Remove(cv);
        _context.SaveChanges();
        TempData["Success"] = "Xóa chức vụ thành công!";
        return RedirectToAction("Index");
    }
}