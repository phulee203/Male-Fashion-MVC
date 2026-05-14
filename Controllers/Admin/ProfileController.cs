using System.Linq;
using System.Web.Mvc;
using malefashion.Models; // Namespace chứa Model DB

namespace malefashion.Controllers.Admin
{
    // Kế thừa AdminBaseController để bắt buộc đăng nhập
    public class ProfileController : AdminBaseController
    {
        private malefashionEntities db = new malefashionEntities();

        // 1. Xem và sửa thông tin cá nhân
        // GET: Admin/Profile
        public ActionResult Index()
        {
            var currentUser = Session["Admin_User"] as USERS;
            var user = db.USERS.Find(currentUser.USER_ID);
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(USERS formData)
        {
            var currentUser = Session["Admin_User"] as USERS;
            var user = db.USERS.Find(currentUser.USER_ID);

            if (user != null)
            {
                user.FIRST_NAME = formData.FIRST_NAME;
                user.LAST_NAME = formData.LAST_NAME;
                user.PHONE = formData.PHONE;
                user.ADDRESS = formData.ADDRESS;

                db.SaveChanges();

                Session["Admin_Name"] = user.LAST_NAME + " " + user.FIRST_NAME;
                Session["Admin_User"] = user;

                ViewBag.Success = "Cập nhật hồ sơ thành công!";
            }

            // Render lại Index cùng thông báo trong ViewBag
            var refreshed = db.USERS.Find(currentUser.USER_ID);
            return View("Index", refreshed);
        }

        // 2. Đổi mật khẩu
        // GET: Admin/Profile/ChangePassword
        public ActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DoChangePassword(string current_password, string new_password, string confirm_password)
        {
            var sessionUser = Session["Admin_User"] as USERS;
            var user = db.USERS.Find(sessionUser.USER_ID);

            bool isOldPassCorrect = false;
            try
            {
                isOldPassCorrect = BCrypt.Net.BCrypt.Verify(current_password, user.PASSWORD);
            }
            catch
            {
                if (user.PASSWORD == current_password) isOldPassCorrect = true;
            }

            if (!isOldPassCorrect)
            {
                ViewBag.Error = "Mật khẩu hiện tại không đúng.";
                return View("ChangePassword");
            }

            if (new_password != confirm_password)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp.";
                return View("ChangePassword");
            }

            if (new_password.Length < 6)
            {
                ViewBag.Error = "Mật khẩu mới phải có ít nhất 6 ký tự.";
                return View("ChangePassword");
            }

            user.PASSWORD = BCrypt.Net.BCrypt.HashPassword(new_password);
            db.SaveChanges();

            // Đăng xuất và hiển thị thông báo trên trang đăng nhập
            Session.Clear();
            Session.Abandon();
            ViewBag.Success = "Đổi mật khẩu thành công. Vui lòng đăng nhập lại.";

            // Render trực tiếp View Login để giữ ViewBag (không redirect)
            return View("~/Views/Auth/Login.cshtml");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}