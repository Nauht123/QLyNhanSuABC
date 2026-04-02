using Microsoft.AspNetCore.Mvc;
using QLyNhanSuABC.Models;

namespace QLyNhanSuABC.Controllers;

public class AuthController : Controller
{
    private readonly AppDbContext _context;
    public AuthController(AppDbContext context) => _context = context;

    public IActionResult Login() => View();

    [HttpPost]
    public IActionResult Login(string tenDangNhap, string matKhau)
    {
        var tk = _context.TaiKhoans
            .FirstOrDefault(x => x.TenDangNhap == tenDangNhap && x.MatKhau == matKhau);

        if (tk == null)
        {
            ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu!";
            return View();
        }

        //  Lưu vào Cookie thay vì Session
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Expires = DateTime.Now.AddMinutes(30),
            SameSite = SameSiteMode.Strict
        };

        Response.Cookies.Append("TenDangNhap", tk.TenDangNhap, cookieOptions);
        Response.Cookies.Append("Role", tk.Role, cookieOptions);
        Response.Cookies.Append("MaTK", tk.MaTK.ToString(), cookieOptions);

        if (tk.MaNV.HasValue)
            Response.Cookies.Append("MaNV", tk.MaNV.Value.ToString(), cookieOptions);

        return RedirectToAction("Index", "Dashboard");
    }

    public IActionResult Register() => View();

    [HttpPost]
    public IActionResult Register(string tenDangNhap, string matKhau, string xacNhanMatKhau)
    {
        if (matKhau != xacNhanMatKhau)
        {
            ViewBag.Error = "Mật khẩu xác nhận không khớp!";
            return View();
        }

        var existed = _context.TaiKhoans
            .Any(x => x.TenDangNhap == tenDangNhap);

        if (existed)
        {
            ViewBag.Error = "Tên đăng nhập đã tồn tại!";
            return View();
        }

        var tk = new TaiKhoan
        {
            TenDangNhap = tenDangNhap,
            MatKhau = matKhau,
            Role = "NhanVien" 
        };

        _context.TaiKhoans.Add(tk);
        _context.SaveChanges();

        TempData["Success"] = "Tạo tài khoản thành công! Vui lòng đăng nhập.";
        return RedirectToAction("Login");
    }

    public IActionResult Logout()
    {
        //  Xóa Cookie
        Response.Cookies.Delete("TenDangNhap");
        Response.Cookies.Delete("Role");
        Response.Cookies.Delete("MaTK");
        Response.Cookies.Delete("MaNV");
        return RedirectToAction("Login");
    }
}