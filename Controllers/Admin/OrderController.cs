using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using malefashion.Models;

namespace malefashion.Controllers.Admin
{
    public class OrderController : AdminBaseController
    {
        private malefashionEntities db = new malefashionEntities();

        // GET: Admin/Order
        public ActionResult Index(string search = "")
        {
            var viewModel = new OrdersViewModel();

            var q = db.ORDERS
                .Include(o => o.COUPONS) // Eager load Coupon
                .OrderByDescending(o => o.ORDER_ID)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                q = q.Where(o =>
                    o.ORDER_ID.ToString().Contains(s) ||
                    (o.BILLING_EMAIL != null && o.BILLING_EMAIL.ToLower().Contains(s)) ||
                    (o.BILLING_PHONE != null && o.BILLING_PHONE.ToLower().Contains(s))
                );
                viewModel.Search = search;
            }

            viewModel.Orders = q.ToList();
            return View(viewModel);
        }

        // GET: Admin/Order/Show/5
        public ActionResult Show(int id)
        {
            var o = db.ORDERS.Include(x => x.COUPONS).FirstOrDefault(x => x.ORDER_ID == id);
            if (o == null)
            {
                ViewBag.Error = "Không tìm thấy đơn hàng.";
                // Return về Index nếu lỗi
                var viewModel = new OrdersViewModel();
                viewModel.Orders = db.ORDERS.OrderByDescending(x => x.ORDER_ID).ToList();
                return View("Index", viewModel);
            }

            var vm = new OrdersViewModel();
            vm.Order = o;
            // Load Items kèm Variant/Product/Image để hiển thị
            vm.OrderItems = db.ORDER_ITEMS
                .Include(i => i.PRODUCT_VARIANTS)
                .Include(i => i.PRODUCT_VARIANTS.PRODUCTS)
                .Include(i => i.PRODUCT_VARIANTS.SIZES)
                .Include(i => i.PRODUCT_VARIANTS.COLORS)
                .Where(i => i.ORDER_ID == id)
                .ToList();

            return View(vm);
        }

        // GET: Admin/Order/Edit/5
        public ActionResult Edit(int id)
        {
            var o = db.ORDERS.Find(id);
            if (o == null)
            {
                ViewBag.Error = "Không tìm thấy đơn hàng.";
                // Return về Index nếu lỗi
                var viewModel = new OrdersViewModel();
                viewModel.Orders = db.ORDERS.OrderByDescending(x => x.ORDER_ID).ToList();
                return View("Index", viewModel);
            }

            var vm = new OrdersViewModel();
            vm.Order = o;
            return View(vm);
        }

        // POST: Admin/Order/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(int ORDER_ID, string STATUS, string ORDER_NOTES)
        {
            var o = db.ORDERS.Include(x => x.COUPONS).FirstOrDefault(x => x.ORDER_ID == ORDER_ID);

            if (o == null)
            {
                ViewBag.Error = "Không tìm thấy đơn hàng.";
                // Return Index
                var vmIndex = new OrdersViewModel();
                vmIndex.Orders = db.ORDERS.OrderByDescending(x => x.ORDER_ID).ToList();
                return View("Index", vmIndex);
            }

            // Update logic
            o.STATUS = STATUS;
            o.ORDER_NOTES = ORDER_NOTES;
            db.SaveChanges();

            ViewBag.Success = "Đã cập nhật đơn hàng.";

            // Thay vì RedirectToAction("Show"), ta query lại data cần thiết cho Show View và trả về View("Show")
            var vm = new OrdersViewModel();
            vm.Order = o;
            vm.OrderItems = db.ORDER_ITEMS
                .Include(i => i.PRODUCT_VARIANTS)
                .Include(i => i.PRODUCT_VARIANTS.PRODUCTS)
                .Include(i => i.PRODUCT_VARIANTS.SIZES)
                .Include(i => i.PRODUCT_VARIANTS.COLORS)
                .Where(i => i.ORDER_ID == ORDER_ID)
                .ToList();

            return View("Show", vm);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}