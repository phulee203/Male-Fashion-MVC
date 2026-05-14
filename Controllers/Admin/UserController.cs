using System;
using System.Collections.Generic;
using System.Data.Entity; 
using System.Linq;
using System.Web.Mvc;
using malefashion.Models;

namespace malefashion.Controllers.Admin
{
    public class UserController : AdminBaseController
    {
        private malefashionEntities db = new malefashionEntities();

        // GET: Admin/User
        public ActionResult Index()
        {
            // Điều hướng mặc định về danh sách nhân viên
            return RedirectToAction("Staff");
        }

        public ActionResult Staff(string q = "")
        {
            var query = db.USERS.Where(u => u.ROLE == "admin" || u.ROLE == "staff");

            if (!string.IsNullOrEmpty(q))
            {
                q = q.ToLower().Trim();
                query = query.Where(u =>
                    u.EMAIL.ToLower().Contains(q) ||
                    u.FIRST_NAME.ToLower().Contains(q) ||
                    u.LAST_NAME.ToLower().Contains(q) ||
                    u.PHONE.Contains(q)
                );
            }

            ViewBag.SearchQuery = q;
            return View(query.OrderByDescending(u => u.USER_ID).ToList());
        }

        public ActionResult Customer(string q = "")
        {
            var query = db.USERS.Where(u => u.ROLE == "customer");

            if (!string.IsNullOrEmpty(q))
            {
                q = q.ToLower().Trim();
                query = query.Where(u =>
                    u.EMAIL.ToLower().Contains(q) ||
                    u.FIRST_NAME.ToLower().Contains(q) ||
                    u.LAST_NAME.ToLower().Contains(q) ||
                    u.PHONE.Contains(q)
                );
            }

            ViewBag.SearchQuery = q;
            return View(query.OrderByDescending(u => u.USER_ID).ToList());
        }
        
        // --- CÁC ACTION XỬ LÝ DỮ LIỆU (CRUD) ---

        // GET: Admin/User/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/User/Store
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(USERS user)
        {
            if (ModelState.IsValid)
            {
                if (db.USERS.Any(u => u.EMAIL == user.EMAIL))
                {
                    ModelState.AddModelError("EMAIL", "Email này đã được sử dụng.");
                    return View(user);
                }

                string defaultPassword = "123456";
                user.PASSWORD = BCrypt.Net.BCrypt.HashPassword(defaultPassword);

                user.CREATED_AT = DateTime.Now;
                if (string.IsNullOrEmpty(user.STATUS)) user.STATUS = "active";
                if (string.IsNullOrEmpty(user.ROLE)) user.ROLE = "staff";

                db.USERS.Add(user);
                db.SaveChanges();

                // Thay TempData bằng ViewBag và trả về danh sách Staff
                ViewBag.Success = "Thêm nhân viên thành công";
                ViewBag.SearchQuery = "";
                var staffList = db.USERS
                    .Where(u => u.ROLE == "admin" || u.ROLE == "staff")
                    .OrderByDescending(u => u.USER_ID)
                    .ToList();
                return View("Staff", staffList);
            }
            return View(user);
        }

        // GET: Admin/User/Edit/5
        public ActionResult Edit(int id)
        {
            var user = db.USERS.Find(id);
            if (user == null) return HttpNotFound();

            return View(user);
        }

        // POST: Admin/User/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(USERS user)
        {
            if (ModelState.IsValid)
            {
                var oldUser = db.USERS.Find(user.USER_ID);
                if (oldUser != null)
                {
                    if (oldUser.EMAIL != user.EMAIL && db.USERS.Any(u => u.EMAIL == user.EMAIL))
                    {
                        ModelState.AddModelError("EMAIL", "Email này đã được sử dụng.");
                        return View(user);
                    }

                    oldUser.FIRST_NAME = user.FIRST_NAME;
                    oldUser.LAST_NAME = user.LAST_NAME;
                    oldUser.EMAIL = user.EMAIL;
                    oldUser.PHONE = user.PHONE;
                    oldUser.ADDRESS = user.ADDRESS;
                    oldUser.ROLE = user.ROLE;
                    oldUser.STATUS = user.STATUS;

                    if (!string.IsNullOrEmpty(user.PASSWORD))
                    {
                        oldUser.PASSWORD = BCrypt.Net.BCrypt.HashPassword(user.PASSWORD);
                    }

                    db.SaveChanges();

                    // Thông báo thành công bằng ViewBag, trả về danh sách phù hợp
                    ViewBag.Success = "Cập nhật thành công!";
                    ViewBag.SearchQuery = "";

                    if (oldUser.ROLE == "customer")
                    {
                        var customers = db.USERS
                            .Where(u => u.ROLE == "customer")
                            .OrderByDescending(u => u.USER_ID)
                            .ToList();
                        return View("Customer", customers);
                    }
                    else
                    {
                        var staff = db.USERS
                            .Where(u => u.ROLE == "admin" || u.ROLE == "staff")
                            .OrderByDescending(u => u.USER_ID)
                            .ToList();
                        return View("Staff", staff);
                    }
                }
            }
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ToggleStatus(int id)
        {
            var user = db.USERS.Find(id);
            if (user != null)
            {
                user.STATUS = (user.STATUS == "active") ? "inactive" : "active";
                db.SaveChanges();
                ViewBag.Success = "Đã đổi trạng thái.";
            }

            // Trả về đúng trang gọi (Staff/Customer) kèm thông báo qua ViewBag
            ViewBag.SearchQuery = "";

            if (user != null && user.ROLE == "customer")
            {
                var customers = db.USERS
                    .Where(u => u.ROLE == "customer")
                    .OrderByDescending(u => u.USER_ID)
                    .ToList();
                return View("Customer", customers);
            }

            var staff = db.USERS
                .Where(u => u.ROLE == "admin" || u.ROLE == "staff")
                .OrderByDescending(u => u.USER_ID)
                .ToList();
            return View("Staff", staff);
        }

        // Giải phóng kết nối
        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}