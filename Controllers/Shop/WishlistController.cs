using System;
using System.Linq;
using System.Web.Mvc;
using malefashion.Models;
using System.Collections.Generic;
using System.Data.Entity; // <-- thêm

namespace malefashion.Controllers.Shop
{
    public class WishlistController : Controller
    {
        private malefashionEntities db = new malefashionEntities();
        private USERS CurrentUser => Session["CurrentUser"] as USERS;

        public ActionResult Index()
        {
            // Lấy danh sách PRODUCTS theo login / guest
            List<PRODUCTS> products;

            if (CurrentUser != null)
            {
                var userId = CurrentUser.USER_ID;

                products = db.WISHLIST
                    .Where(w => w.USER_ID == userId)
                    .Select(w => w.PRODUCTS)
                    .Include(p => p.PRODUCT_IMAGES)
                    .Include(p => p.PRODUCT_VARIANTS)
                    .ToList();
            }
            else
            {
                var guestIds = Session["WishlistProductIds"] as List<int> ?? new List<int>();

                products = db.PRODUCTS
                    .Where(p => guestIds.Contains(p.PRODUCT_ID))
                    .Include(p => p.PRODUCT_IMAGES)
                    .Include(p => p.PRODUCT_VARIANTS)
                    .ToList();
            }

            // Map sang ProductItemView để dùng lại _ProductItem
            var model = products.Select(p =>
            {
                var firstVariant = p.PRODUCT_VARIANTS
                    .OrderBy(v => v.VARIANT_ID)
                    .FirstOrDefault();

                var thumbnail = p.PRODUCT_IMAGES
                    .FirstOrDefault(i => i.IS_THUMBNAIL == true)
                    ?? p.PRODUCT_IMAGES.FirstOrDefault();

                var ratingDecimal = p.RATING ?? 0m;
                var ratingInt = (int)Math.Round(ratingDecimal);
                if (ratingInt < 0) ratingInt = 0;
                if (ratingInt > 5) ratingInt = 5;

                return new ProductItemView
                {
                    ProductId = p.PRODUCT_ID,
                    Name = p.PRODUCT_NAME,
                    IsNewArrival = p.IS_NEW_ARRIVAL ?? false,
                    IsHotSale = p.IS_HOT_SALE ?? false,
                    IsBestSeller = p.IS_BEST_SELLER ?? false,
                    IsInWishlist = true, // vì đang ở trang wishlist
                    ImageUrl = thumbnail != null
                        ? thumbnail.IMAGE_URL
                        : "https://placehold.co/400x520?text=No+Image",
                    Price = firstVariant != null ? firstVariant.PRICE : 0,
                    Rating = ratingInt,
                    // Colors để trống cũng được, view đã xử lý default
                    Colors = new List<string>(),
                    VariantId = firstVariant != null ? firstVariant.VARIANT_ID : 0
                };
            }).ToList();

            return View(model);
        }

        [HttpPost]
        public ActionResult AddToWishlist(int PRODUCT_ID)
        {
            // 1. KHÁCH CHƯA ĐĂNG NHẬP → LƯU TRONG SESSION
            if (CurrentUser == null)
            {
                var list = Session["WishlistProductIds"] as List<int> ?? new List<int>();
                bool added;

                if (list.Contains(PRODUCT_ID))
                {
                    list.Remove(PRODUCT_ID);
                    added = false;
                }
                else
                {
                    list.Add(PRODUCT_ID);
                    added = true;
                }

                Session["WishlistProductIds"] = list;

                return Json(new
                {
                    success = true,
                    state = added ? "added" : "removed",
                    isGuest = true
                });
            }

            // 2. USER ĐÃ ĐĂNG NHẬP → LƯU TRONG DB
            var userId = CurrentUser.USER_ID;

            var existing = db.WISHLIST.FirstOrDefault(w =>
                w.USER_ID == userId && w.PRODUCT_ID == PRODUCT_ID);

            if (existing != null)
            {
                db.WISHLIST.Remove(existing);
                db.SaveChanges();

                return Json(new
                {
                    success = true,
                    state = "removed",
                    isGuest = false
                });
            }
            else
            {
                var item = new WISHLIST
                {
                    USER_ID = userId,
                    PRODUCT_ID = PRODUCT_ID
                };
                db.WISHLIST.Add(item);
                db.SaveChanges();

                return Json(new
                {
                    success = true,
                    state = "added",
                    isGuest = false
                });
            }
        }

        public ActionResult Clear()
        {
            if (CurrentUser != null)
            {
                var userId = CurrentUser.USER_ID;

                var items = db.WISHLIST.Where(w => w.USER_ID == userId).ToList();
                db.WISHLIST.RemoveRange(items);
                db.SaveChanges();
            }
            else
            {
                Session["WishlistProductIds"] = new List<int>();
            }

            return RedirectToAction("Index");
        }
    }
}