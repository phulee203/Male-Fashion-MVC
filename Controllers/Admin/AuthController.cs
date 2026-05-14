using System.Linq;
using System.Web.Mvc;
using malefashion.Models; // Namespace chứa DB Context và USER

namespace malefashion.Controllers.Admin
{
    public class AuthController : Controller
    {
        malefashionEntities db = new malefashionEntities();

        public ActionResult Login()
        {
            // Nếu đã đăng nhập rồi thì đá sang trang chủ Admin luôn, không hiện form login nữa
            if (Session["Admin_User"] != null)
            {
                return RedirectToAction("Index", "Revenue"); 
            }
            return View();
        }

        [HttpPost]
        public ActionResult DoLogin(string email, string password)
        {
            // 1. Tìm user theo Email trước (chưa check pass vội)
            var user = db.USERS.FirstOrDefault(u =>
                u.EMAIL == email &&
                (u.ROLE == "admin" || u.ROLE == "staff")
            );

            if (user != null)
            {
                // 2. Kiểm tra trạng thái
                if (user.STATUS != "active")
                {
                    return Json(new { success = false, message = "Tài khoản đã bị khóa." });
                }

                // 3. Kiểm tra mật khẩu bằng BCrypt Verify
                bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.PASSWORD);

                if (isPasswordValid)
                {
                    Session["Admin_User"] = user;
                    Session["Admin_Name"] = user.LAST_NAME + " " + user.FIRST_NAME;
                    Session["Admin_Role"] = user.ROLE;
                    return Json(new { success = true });
                }
            }

            return Json(new { success = false, message = "Email hoặc mật khẩu không chính xác." });
        }

        public ActionResult Logout()
        {
            // Xóa sạch Session
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Login");
        }
    }
}