using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace QLyNhanSuABC.Controllers;

public class BaseController : Controller
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        // ✅ Đọc từ Cookie thay vì Session
        var role = context.HttpContext.Request.Cookies["Role"];
        var tenDangNhap = context.HttpContext.Request.Cookies["TenDangNhap"];

        if (string.IsNullOrEmpty(role))
        {
            context.HttpContext.Response.Cookies.Delete("Role");
            context.Result = RedirectToAction("Login", "Auth");
            return;
        }

        ViewBag.Role = role;
        ViewBag.TenDangNhap = tenDangNhap;
        base.OnActionExecuting(context);
    }
}