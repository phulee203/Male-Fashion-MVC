using System.Web.Mvc;
using System.Web.Routing;

namespace malefashion.Controllers.Admin
{
    public class AdminBaseController : Controller
    {
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // 1. Kiểm tra Session đăng nhập
            var adminSession = Session["Admin_User"];

            if (adminSession == null)
            {
                // Nếu chưa đăng nhập -> Đá về trang Login
                filterContext.Result = new RedirectToRouteResult(new RouteValueDictionary(new
                {
                    controller = "Auth",
                    action = "Login",
                }));
            }

            base.OnActionExecuting(filterContext);
        }
    }
}