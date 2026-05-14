using System;
using System.Linq;
using System.Web.Mvc;
using malefashion.Models;
using System.Collections.Generic;

namespace malefashion.Controllers.Shop
{
    public class CartController : Controller
    {
        private malefashionEntities db = new malefashionEntities();
        private USERS CurrentUser => Session["CurrentUser"] as USERS;

        private List<CartItemView> GetCartItems()
        {
            var result = new List<CartItemView>();

            if (CurrentUser != null)
            {
                var userId = CurrentUser.USER_ID;
                var cartDb = db.CART.FirstOrDefault(c => c.USER_ID == userId);
                if (cartDb == null) return result;

                var items = db.CART_ITEMS
                    .Where(ci => ci.CART_ID == cartDb.CART_ID)
                    .ToList();

                foreach (var ci in items)
                {
                    var v = ci.PRODUCT_VARIANTS;
                    if (v == null) continue;
                    var p = v.PRODUCTS;
                    if (p == null) continue;

                    var img = p.PRODUCT_IMAGES.FirstOrDefault(i => i.IS_THUMBNAIL == true)
                              ?? p.PRODUCT_IMAGES.FirstOrDefault();

                    result.Add(new CartItemView
                    {
                        ProductId = p.PRODUCT_ID,
                        VariantId = v.VARIANT_ID,
                        Name = p.PRODUCT_NAME,
                        UnitPrice = ci.UNIT_PRICE ?? v.PRICE,
                        Quantity = ci.QUANTITY,
                        Size = v.SIZES?.SIZE_NAME,
                        Color = v.COLORS?.COLOR_NAME,
                        ImageUrl = img != null ? img.IMAGE_URL : "~/dist/img/product/product-2.jpg"
                    });
                }
            }
            else
            {
                var cart = Session["Cart"] as Dictionary<int, int> ?? new Dictionary<int, int>();
                if (!cart.Any()) return result;

                var variantIds = cart.Keys.ToList();
                var variants = db.PRODUCT_VARIANTS
                    .Where(v => variantIds.Contains(v.VARIANT_ID))
                    .ToList();

                foreach (var kv in cart)
                {
                    var v = variants.FirstOrDefault(x => x.VARIANT_ID == kv.Key);
                    if (v == null) continue;
                    var p = v.PRODUCTS;
                    if (p == null) continue;

                    var img = p.PRODUCT_IMAGES.FirstOrDefault(i => i.IS_THUMBNAIL == true)
                              ?? p.PRODUCT_IMAGES.FirstOrDefault();

                    result.Add(new CartItemView
                    {
                        ProductId = p.PRODUCT_ID,
                        VariantId = v.VARIANT_ID,
                        Name = p.PRODUCT_NAME,
                        UnitPrice = v.PRICE,
                        Quantity = kv.Value,
                        Size = v.SIZES?.SIZE_NAME,
                        Color = v.COLORS?.COLOR_NAME,
                        ImageUrl = img != null ? img.IMAGE_URL : "~/dist/img/product/product-2.jpg"
                    });
                }
            }

            return result;
        }

        public ActionResult Index()
        {
            var items = GetCartItems();
            var subtotal = items.Sum(x => x.LineTotal);

            decimal discount = 0;
            string appliedCode = Session["AppliedCouponCode"] as string;

            if (!string.IsNullOrEmpty(appliedCode) && subtotal > 0)
            {
                var coupon = db.COUPONS.FirstOrDefault(c =>
                    c.COUPON_CODE == appliedCode &&
                    c.IS_ACTIVE == true &&
                    (c.EXPIRY_DATE == null || c.EXPIRY_DATE >= DateTime.Now));

                if (coupon != null)
                {
                    var value = coupon.DISCOUNT_VALUE ?? 0m;
                    if (coupon.DISCOUNT_TYPE == "PERCENTAGE")
                    {
                        discount = Math.Round(subtotal * value / 100m, 0);
                    }
                    else if (coupon.DISCOUNT_TYPE == "FIXED_AMOUNT")
                    {
                        discount = value;
                    }
                    if (discount > subtotal) discount = subtotal;
                }
                else
                {
                    // Mã không còn hợp lệ -> xóa
                    Session["AppliedCouponCode"] = null;
                }
            }

            ViewBag.Subtotal = subtotal;
            ViewBag.Discount = discount;
            ViewBag.Total = subtotal - discount;
            ViewBag.AppliedCouponCode = appliedCode;
            ViewBag.CouponMessage = Session["CouponMessage"];
            Session["CouponMessage"] = null;

            return View(items);
        }

        [HttpPost]
        public ActionResult AddToCart(int VARIANT_ID, int QUANTITY = 1)
        {
            if (QUANTITY < 1) QUANTITY = 1;

            // KHÁCH CHƯA ĐĂNG NHẬP → LƯU CART TRONG SESSION (variantId -> quantity)
            if (CurrentUser == null)
            {
                var cart = Session["Cart"] as Dictionary<int, int> ?? new Dictionary<int, int>();

                if (cart.ContainsKey(VARIANT_ID))
                    cart[VARIANT_ID] += QUANTITY;
                else
                    cart[VARIANT_ID] = QUANTITY;

                Session["Cart"] = cart;

                var totalItems = cart.Values.Sum();

                return Json(new
                {
                    success = true,
                    isGuest = true,
                    totalItems
                });
            }

            // USER ĐÃ ĐĂNG NHẬP → LƯU TRONG DB
            var userId = CurrentUser.USER_ID;

            // Tìm hoặc tạo CART cho user
            var cartDb = db.CART.FirstOrDefault(c => c.USER_ID == userId);
            if (cartDb == null)
            {
                cartDb = new CART
                {
                    USER_ID = userId,
                    CREATED_AT = DateTime.Now
                };
                db.CART.Add(cartDb);
                db.SaveChanges();
            }

            // Tìm item theo CART_ID + VARIANT_ID
            var item = db.CART_ITEMS.FirstOrDefault(ci =>
                ci.CART_ID == cartDb.CART_ID && ci.VARIANT_ID == VARIANT_ID);

            if (item == null)
            {
                var variant = db.PRODUCT_VARIANTS.FirstOrDefault(v => v.VARIANT_ID == VARIANT_ID);
                if (variant == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Variant not found"
                    });
                }

                item = new CART_ITEMS
                {
                    CART_ID = cartDb.CART_ID,
                    VARIANT_ID = VARIANT_ID,
                    QUANTITY = QUANTITY,
                    UNIT_PRICE = variant.PRICE
                };
                db.CART_ITEMS.Add(item);
            }
            else
            {
                item.QUANTITY += QUANTITY;
            }

            db.SaveChanges();

            var totalItemsDb = db.CART_ITEMS
                .Where(ci => ci.CART_ID == cartDb.CART_ID)
                .Sum(ci => ci.QUANTITY);

            return Json(new
            {
                success = true,
                isGuest = false,
                totalItems = totalItemsDb
            });
        }

        // Cập nhật số lượng (dùng cho cả user login và guest / Session)
        public ActionResult UpdateCart(int VARIANT_ID, int QUANTITY)
        {
            if (QUANTITY < 1) QUANTITY = 1;

            if (CurrentUser == null)
            {
                var cart = Session["Cart"] as Dictionary<int, int> ?? new Dictionary<int, int>();
                if (cart.ContainsKey(VARIANT_ID))
                {
                    cart[VARIANT_ID] = QUANTITY;
                    Session["Cart"] = cart;
                }
            }
            else
            {
                var userId = CurrentUser.USER_ID;
                var cartDb = db.CART.FirstOrDefault(c => c.USER_ID == userId);
                if (cartDb != null)
                {
                    var item = db.CART_ITEMS.FirstOrDefault(ci =>
                        ci.CART_ID == cartDb.CART_ID && ci.VARIANT_ID == VARIANT_ID);
                    if (item != null)
                    {
                        item.QUANTITY = QUANTITY;
                        db.SaveChanges();
                    }
                }
            }

            return RedirectToAction("Index");
        }

        // Xóa 1 dòng khỏi giỏ
        public ActionResult RemoveFromCart(int VARIANT_ID)
        {
            if (CurrentUser == null)
            {
                var cart = Session["Cart"] as Dictionary<int, int> ?? new Dictionary<int, int>();
                if (cart.ContainsKey(VARIANT_ID))
                {
                    cart.Remove(VARIANT_ID);
                    Session["Cart"] = cart;
                }
            }
            else
            {
                var userId = CurrentUser.USER_ID;
                var cartDb = db.CART.FirstOrDefault(c => c.USER_ID == userId);
                if (cartDb != null)
                {
                    var item = db.CART_ITEMS.FirstOrDefault(ci =>
                        ci.CART_ID == cartDb.CART_ID && ci.VARIANT_ID == VARIANT_ID);
                    if (item != null)
                    {
                        db.CART_ITEMS.Remove(item);
                        db.SaveChanges();
                    }
                }
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult ApplyCoupon(string code)
        {
            code = (code ?? "").Trim().ToUpper();

            if (string.IsNullOrEmpty(code))
            {
                Session["AppliedCouponCode"] = null;
                Session["CouponMessage"] = "Vui lòng nhập mã giảm giá.";
                return RedirectToAction("Index");
            }

            var coupon = db.COUPONS.FirstOrDefault(c =>
                c.COUPON_CODE.ToUpper() == code &&
                c.IS_ACTIVE == true &&
                (c.EXPIRY_DATE == null || c.EXPIRY_DATE >= DateTime.Now));

            if (coupon == null)
            {
                Session["AppliedCouponCode"] = null;
                Session["CouponMessage"] = "Mã giảm giá không hợp lệ hoặc đã hết hạn.";
            }
            else
            {
                Session["AppliedCouponCode"] = coupon.COUPON_CODE;
                Session["CouponMessage"] = "Áp dụng mã giảm giá thành công.";
            }

            return RedirectToAction("Index");
        }

        // GET: Cart/Checkout
        public ActionResult Checkout()
        {
            // BẮT BUỘC ĐĂNG NHẬP
            if (CurrentUser == null)
            {
                return RedirectToAction(
                    "Login",
                    "Home",
                    new { returnUrl = Url.Action("Checkout", "Cart") }
                );
            }

            var items = GetCartItems();
            if (items == null || !items.Any())
                return RedirectToAction("Index");

            var subtotal = items.Sum(x => x.LineTotal);

            decimal discount = 0;
            COUPONS coupon = null;
            var code = Session["AppliedCouponCode"] as string;

            if (!string.IsNullOrEmpty(code) && subtotal > 0)
            {
                coupon = db.COUPONS.FirstOrDefault(c =>
                    c.COUPON_CODE == code &&
                    c.IS_ACTIVE == true &&
                    (c.EXPIRY_DATE == null || c.EXPIRY_DATE >= DateTime.Now));

                if (coupon != null)
                {
                    var value = coupon.DISCOUNT_VALUE ?? 0m;
                    if (coupon.DISCOUNT_TYPE == "PERCENTAGE")
                        discount = Math.Round(subtotal * value / 100m, 0);
                    else if (coupon.DISCOUNT_TYPE == "FIXED_AMOUNT")
                        discount = value;
                    if (discount > subtotal) discount = subtotal;
                }
            }

            ViewBag.CartItems = items;
            ViewBag.Subtotal = subtotal;
            ViewBag.Discount = discount;
            ViewBag.Total = subtotal - discount;

            var model = new OrderView
            {
                FirstName = CurrentUser.FIRST_NAME,
                LastName  = CurrentUser.LAST_NAME,
                Email     = CurrentUser.EMAIL,
                Phone     = CurrentUser.PHONE,
                Address   = CurrentUser.ADDRESS
            };

            return View(model);
        }

        // POST: Cart/Checkout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Checkout(OrderView model)
        {
            // BẮT BUỘC ĐĂNG NHẬP
            if (CurrentUser == null)
            {
                return RedirectToAction(
                    "Login",
                    "Home",
                    new { returnUrl = Url.Action("Checkout", "Cart") }
                );
            }

            var items = GetCartItems();
            if (items == null || !items.Any())
                return RedirectToAction("Index");

            var subtotal = items.Sum(x => x.LineTotal);

            decimal discount = 0;
            COUPONS coupon = null;
            var code = Session["AppliedCouponCode"] as string;

            if (!string.IsNullOrEmpty(code) && subtotal > 0)
            {
                coupon = db.COUPONS.FirstOrDefault(c =>
                    c.COUPON_CODE == code &&
                    c.IS_ACTIVE == true &&
                    (c.EXPIRY_DATE == null || c.EXPIRY_DATE >= DateTime.Now));

                if (coupon != null)
                {
                    var value = coupon.DISCOUNT_VALUE ?? 0m;
                    if (coupon.DISCOUNT_TYPE == "PERCENTAGE")
                        discount = Math.Round(subtotal * value / 100m, 0);
                    else if (coupon.DISCOUNT_TYPE == "FIXED_AMOUNT")
                        discount = value;
                    if (discount > subtotal) discount = subtotal;
                }
            }

            var order = new ORDERS
            {
                USER_ID        = CurrentUser.USER_ID,
                COUPON_ID      = coupon?.COUPON_ID,
                ORDER_DATE     = DateTime.Now,
                STATUS         = "Pending",
                PAYMENT_METHOD = "COD",
                BILLING_NAME   = ((model.FirstName ?? "") + " " + (model.LastName ?? "")).Trim(),
                BILLING_PHONE  = model.Phone,
                BILLING_EMAIL  = model.Email,
                SHIPPING_ADDRESS = (model.Address ?? "") +
                                   (string.IsNullOrWhiteSpace(model.City) ? "" : ", " + model.City),
                ORDER_NOTES    = model.Note,
                DISCOUNT_AMOUNT = discount
            };

            db.ORDERS.Add(order);
            db.SaveChanges();

            foreach (var item in items)
            {
                db.ORDER_ITEMS.Add(new ORDER_ITEMS
                {
                    ORDER_ID  = order.ORDER_ID,
                    VARIANT_ID = item.VariantId,
                    QUANTITY   = item.Quantity,
                    UNIT_PRICE = item.UnitPrice
                });
            }
            db.SaveChanges();

            // Clear cart
            var userId = CurrentUser.USER_ID;
            var cartDb = db.CART.FirstOrDefault(c => c.USER_ID == userId);
            if (cartDb != null)
            {
                var dbItems = db.CART_ITEMS.Where(ci => ci.CART_ID == cartDb.CART_ID);
                db.CART_ITEMS.RemoveRange(dbItems);
                db.SaveChanges();
            }

            Session["AppliedCouponCode"] = null;

            return RedirectToAction("OrderSuccess", new { ORDER_ID = order.ORDER_ID });
        }

        public ActionResult OrderSuccess(int? ORDER_ID = 0)
        {
            ViewBag.OrderId = ORDER_ID;
            return View();
        }

        public ActionResult HistoryOrder()
        {
            if (CurrentUser == null)
            {
                return RedirectToAction(
                    "Login",
                    "Home",
                    new { returnUrl = Url.Action("HistoryOrder", "Cart") }
                );
            }

            var userId = CurrentUser.USER_ID;
            var orders = db.ORDERS
                .Where(o => o.USER_ID == userId)
                .OrderByDescending(o => o.ORDER_DATE)
                .ToList();

            return View(orders);
        }
    }
}