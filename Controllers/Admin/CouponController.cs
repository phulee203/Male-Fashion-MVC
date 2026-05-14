using System;
using System.Linq;
using System.Web.Mvc;
using malefashion.Models;

namespace malefashion.Controllers.Admin
{
    public class CouponController : AdminBaseController
    {
        private malefashionEntities db = new malefashionEntities();

        // GET: Admin/Coupon
        public ActionResult Index(string search, string status)
        {

            var q = db.COUPONS.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim().ToLower();
                q = q.Where(c => c.COUPON_CODE.ToLower().Contains(search));
            }

            switch (status)
            {
                case "1":
                    q = q.Where(c => c.IS_ACTIVE == true);
                    break;
                case "0":
                    q = q.Where(c => c.IS_ACTIVE == false);
                    break;
                case "-":
                    q = q;
                    break;
                default:
                    // Unknown status: no filter applied
                    break;
            }


            return View(q.OrderByDescending(c => c.COUPON_ID).ToList());
        }

        // GET: Admin/Coupon/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/Coupon/Store
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Store(COUPONS coupon)
        {
            if (string.IsNullOrWhiteSpace(coupon.COUPON_CODE))
            {
                ViewBag.Error = "Mã coupon bắt buộc.";
                return View(coupon); // Trả lại view Create để sửa
            }

            coupon.COUPON_CODE = coupon.COUPON_CODE.Trim().ToUpper();

            if (db.COUPONS.Any(c => c.COUPON_CODE == coupon.COUPON_CODE))
            {
                ViewBag.Error = "Mã coupon đã tồn tại.";
                return View(coupon);
            }

            if (string.IsNullOrEmpty(coupon.DISCOUNT_TYPE))
                coupon.DISCOUNT_TYPE = "PERCENTAGE";

            if (coupon.DISCOUNT_VALUE < 0) coupon.DISCOUNT_VALUE = 0;

            if (coupon.EXPIRY_DATE == null)
            {
                ViewBag.Error = "Vui lòng chọn ngày hết hạn.";
                return View(coupon);
            }

            coupon.IS_ACTIVE = coupon.IS_ACTIVE ?? true;
            db.COUPONS.Add(coupon);
            db.SaveChanges();

            ViewBag.Success = "Đã tạo mã giảm giá.";

            var list = db.COUPONS.OrderByDescending(c => c.COUPON_ID).ToList();
            return View("Index", list);
        }

        // GET: Admin/Coupon/Edit/5
        public ActionResult Edit(int id)
        {
            var c = db.COUPONS.Find(id);
            if (c == null)
            {
                ViewBag.Error = "Không tìm thấy coupon.";
                var list = db.COUPONS.OrderByDescending(x => x.COUPON_ID).ToList();
                return View("Index", list);
            }
            return View(c);
        }

        // POST: Admin/Coupon/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(COUPONS coupon)
        {
            var old = db.COUPONS.Find(coupon.COUPON_ID);
            if (old == null)
            {
                ViewBag.Error = "Không tìm thấy coupon.";
                var list = db.COUPONS.OrderByDescending(x => x.COUPON_ID).ToList();
                return View("Index", list);
            }

            if (string.IsNullOrWhiteSpace(coupon.COUPON_CODE))
            {
                ViewBag.Error = "Mã coupon bắt buộc.";
                return View(coupon); // Ở lại trang Edit
            }

            var newCode = coupon.COUPON_CODE.Trim().ToUpper();
            // Kiểm tra trùng mã (trừ chính nó)
            if (old.COUPON_CODE != newCode && db.COUPONS.Any(c => c.COUPON_CODE == newCode))
            {
                ViewBag.Error = "Mã coupon đã tồn tại.";
                return View(coupon);
            }

            old.COUPON_CODE = newCode;
            old.DISCOUNT_TYPE = string.IsNullOrEmpty(coupon.DISCOUNT_TYPE) ? "PERCENTAGE" : coupon.DISCOUNT_TYPE;
            old.DISCOUNT_VALUE = Math.Max((decimal)0, (decimal)coupon.DISCOUNT_VALUE);
            old.EXPIRY_DATE = coupon.EXPIRY_DATE;
            old.IS_ACTIVE = coupon.IS_ACTIVE ?? old.IS_ACTIVE;

            db.SaveChanges();

            ViewBag.Success = "Đã cập nhật coupon.";

            var q = db.COUPONS.OrderByDescending(c => c.COUPON_ID).ToList();
            return View("Index", q);
        }

        // POST: Admin/Coupon/Toggle/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Toggle(int id)
        {
            var c = db.COUPONS.Find(id);
            if (c != null)
            {
                c.IS_ACTIVE = !(c.IS_ACTIVE ?? false);
                db.SaveChanges();
                ViewBag.Success = "Đã đổi trạng thái.";
            }
            else
            {
                ViewBag.Error = "Không tìm thấy coupon.";
            }

            var list = db.COUPONS.OrderByDescending(x => x.COUPON_ID).ToList();
            return View("Index", list);
        }

        // GET: Admin/Coupon/Delete/5 (Xác nhận xóa)
        public ActionResult Delete(int id)
        {
            var c = db.COUPONS.Find(id);
            if (c == null)
            {
                ViewBag.Error = "Không tìm thấy coupon.";
                var list = db.COUPONS.OrderByDescending(x => x.COUPON_ID).ToList();
                return View("Index", list);
            }
            return View(c);
        }

        // POST: Admin/Coupon/Destroy/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Destroy(int id)
        {
            var c = db.COUPONS.Find(id);
            if (c != null)
            {
                db.COUPONS.Remove(c);
                db.SaveChanges();
                ViewBag.Success = "Đã xóa coupon.";
            }
            else
            {
                ViewBag.Error = "Không tìm thấy coupon.";
            }

            var list = db.COUPONS.OrderByDescending(x => x.COUPON_ID).ToList();
            return View("Index", list);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}