using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace QLyNhanSuABC.Controllers;

public class BaseController : Controller
{
    public override void OnActionExecuting(ActionExecutingContext context)
    {
        var role = HttpContext.Session.GetString("Role");

        if (string.IsNullOrEmpty(role))
        {
            TempData["Warning"] = "Vui lòng đăng nhập để tiếp tục!";
            context.Result = RedirectToAction("Login", "Auth");
            return;
        }

        ViewBag.Role = role;
        ViewBag.TenDangNhap = HttpContext.Session.GetString("TenDangNhap");
        base.OnActionExecuting(context);
    }
}