using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using malefashion.Models;

namespace malefashion.Controllers.Shop
{
    public class HomeController : Controller
    {
        private malefashionEntities db = new malefashionEntities();
        private USERS CurrentUser => Session["CurrentUser"] as USERS;

        [HttpGet]
        public ActionResult Login()
        {
            if (Session["CurrentUser"] != null) return RedirectToAction("Profile");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string email, string password)
        {
            email = (email ?? "").Trim();
            var user = db.USERS.FirstOrDefault(u => u.EMAIL == email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(password ?? "", user.PASSWORD))
            {
                ViewBag.Error = "Email hoặc mật khẩu không đúng.";
                return View();
            }
            if (string.Equals(user.STATUS, "inactive", StringComparison.OrdinalIgnoreCase))
            {
                ViewBag.Error = "Tài khoản đang bị khóa.";
                return View();
            }

            Session["CurrentUser"] = user;
            TempData["Success"] = "Đăng nhập thành công.";
            return View("Index");
        }

        [HttpGet]
        public ActionResult Register()
        {
            if (CurrentUser != null) return RedirectToAction("Profile");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(USERS model, string password, string confirmPassword)
        {
            if ((password ?? "") != (confirmPassword ?? ""))
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp.";
                return View(model);
            }

            var email = (model.EMAIL ?? "").Trim();
            if (db.USERS.Any(u => u.EMAIL == email))
            {
                ViewBag.Error = "Email đã được sử dụng.";
                return View(model);
            }

            var user = new USERS
            {
                FIRST_NAME = model.FIRST_NAME,
                LAST_NAME = model.LAST_NAME,
                EMAIL = email,
                PHONE = model.PHONE,
                ADDRESS = model.ADDRESS,
                ROLE = "customer",
                STATUS = "active",
                CREATED_AT = DateTime.Now,
                PASSWORD = BCrypt.Net.BCrypt.HashPassword(password ?? "")
            };

            db.USERS.Add(user);
            db.SaveChanges();
            Session["CurrentUser"] = user;

            TempData["Success"] = "Đăng ký thành công.";
            return RedirectToAction("Profile");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            Session["CurrentUser"] = null;
            TempData["Success"] = "Đã đăng xuất.";
            return RedirectToAction("Login");
        }

        [HttpGet]
        public ActionResult Profile()
        {
            if (CurrentUser == null) return RedirectToAction("Login");
            var user = db.USERS.Find(CurrentUser.USER_ID);
            if (user == null) return RedirectToAction("Login");
            return View(user);
        }

        [HttpGet]
        public ActionResult ChangePassword()
        {
            if (CurrentUser == null) return RedirectToAction("Login");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(string currentPassword, string newPassword, string confirmNewPassword)
        {
            if (CurrentUser == null) return RedirectToAction("Login");

            var user = db.USERS.Find(CurrentUser.USER_ID);
            if (user == null) return RedirectToAction("Login");

            if (!BCrypt.Net.BCrypt.Verify(currentPassword ?? "", user.PASSWORD))
            {
                ViewBag.Error = "Mật khẩu hiện tại không đúng.";
                return View();
            }
            if ((newPassword ?? "").Length < 6)
            {
                ViewBag.Error = "Mật khẩu mới phải có ít nhất 6 ký tự.";
                return View();
            }
            if (newPassword != confirmNewPassword)
            {
                ViewBag.Error = "Xác nhận mật khẩu mới không khớp.";
                return View();
            }

            user.PASSWORD = BCrypt.Net.BCrypt.HashPassword(newPassword);
            db.SaveChanges();
            TempData["Success"] = "Đổi mật khẩu thành công.";
            return RedirectToAction("Profile");
        }

        private HashSet<int> GetWishlistProductIds()
        {
            if (CurrentUser != null)
            {
                var uid = CurrentUser.USER_ID;
                var dbIds = db.WISHLIST
                              .Where(w => w.USER_ID == uid)
                              .Select(w => w.PRODUCT_ID)
                              .ToList();
                return new HashSet<int>(dbIds);
            }

            var sessionList = Session["WishlistProductIds"] as List<int>;
            return new HashSet<int>(sessionList ?? new List<int>());
        }

        public ActionResult Index()
        {
            var products = db.PRODUCTS
                .OrderByDescending(p => p.CREATED_AT)
                .Take(8)
                .ToList();

            var likedProductIds = GetWishlistProductIds();

            var model = products.Select(p =>
            {
                var thumb = p.PRODUCT_IMAGES?
                               .FirstOrDefault(i => i.IS_THUMBNAIL == true)
                           ?? p.PRODUCT_IMAGES?
                               .FirstOrDefault();

                var imgUrl = thumb?.IMAGE_URL ?? "/dist/img/product/product-1.jpg";

                var defaultVariant = p.PRODUCT_VARIANTS?
                                        .OrderBy(v => v.PRICE)
                                        .FirstOrDefault();

                var price = defaultVariant?.PRICE ?? 0m;
                var variantId = defaultVariant?.VARIANT_ID ?? 0;

                var rating = (int)Math.Round((double)(p.RATING ?? 0));

                var colors = p.PRODUCT_VARIANTS?
                    .Where(v => v.COLORS != null && !string.IsNullOrEmpty(v.COLORS.COLOR_CODE))
                    .Select(v => v.COLORS.COLOR_CODE)
                    .Distinct()
                    .ToList() ?? new List<string>();

                return new ProductItemView
                {
                    ProductId = p.PRODUCT_ID,
                    Name = p.PRODUCT_NAME,
                    IsNewArrival = p.IS_NEW_ARRIVAL == true,
                    IsHotSale = p.IS_HOT_SALE == true,
                    IsBestSeller = p.IS_BEST_SELLER == true,
                    ImageUrl = imgUrl,
                    Price = price,
                    Rating = rating,
                    Colors = colors,
                    IsInWishlist = likedProductIds.Contains(p.PRODUCT_ID),
                    VariantId = variantId
                };
            }).ToList();

            var activeBanners = db.BANNERS
                .Where(b => b.IS_ACTIVE == true)
                .ToList();

            ViewBag.HeroBanners = activeBanners
                .Where(b => b.POSITION == "hero_slider")
                .OrderByDescending(b => b.DISPLAY_ORDER) 
                .ToList();

            ViewBag.PromoBanners = activeBanners
                .Where(b => b.POSITION == "promo_banner")
                .OrderBy(b => b.DISPLAY_ORDER)
                .ToList();

            return View(model);
        }
        public ActionResult About()
        {
            return View();
        }
        public ActionResult Contact()
        {
            // Nếu đã đăng nhập, tự động điền thông tin
            var model = new CONTACTS();
            if (CurrentUser != null)
            {
                var user = db.USERS.Find(CurrentUser.USER_ID);
                if (user != null)
                {
                    model.USER_ID = user.USER_ID;
                    model.NAME = $"{user.FIRST_NAME} {user.LAST_NAME}".Trim();
                    model.EMAIL = user.EMAIL;
                }
            }
            return View(model);
        }

        // POST: /Home/Contact
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Contact(CONTACTS model)
        {
            // Ràng buộc tối thiểu
            var name = (model.NAME ?? "").Trim();
            var email = (model.EMAIL ?? "").Trim();
            var message = (model.MESSAGE ?? "").Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(message))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ Họ tên, Email và Nội dung.";
                return View(model);
            }

            // Nếu đã đăng nhập, gán USER_ID
            if (CurrentUser != null)
            {
                var user = db.USERS.Find(CurrentUser.USER_ID);
                if (user != null)
                {
                    model.USER_ID = user.USER_ID;
                    // Ưu tiên giữ email/name theo form người dùng đã chỉnh sửa
                }
            }

            model.STATUS = "new";
            model.CREATED_AT = DateTime.Now;

            db.CONTACTS.Add(model);
            db.SaveChanges();

            TempData["Success"] = "Gửi liên hệ thành công. Chúng tôi sẽ phản hồi sớm.";
            return RedirectToAction("Contact");
        }
    }
}