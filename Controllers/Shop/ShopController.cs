using System;
using System.Linq;
using System.Web.Mvc;
using malefashion.Models;
using System.Collections.Generic;

namespace malefashion.Controllers.Shop
{
    public class ShopController : Controller
    {
        private malefashionEntities db = new malefashionEntities();
        private USERS CurrentUser => Session["CurrentUser"] as USERS;

        private HashSet<int> GetWishlistProductIds()
        {
            // Logged-in user → DB
            if (CurrentUser != null)
            {
                var uid = CurrentUser.USER_ID;
                var dbIds = db.WISHLIST
                              .Where(w => w.USER_ID == uid)
                              .Select(w => w.PRODUCT_ID)
                              .ToList();
                return new HashSet<int>(dbIds);
            }

            // Guest → Session
            var sessionList = Session["WishlistProductIds"] as List<int>;
            return new HashSet<int>(sessionList ?? new List<int>());
        }

        // GET: Shop
        public ActionResult Index(
            int page = 1,
            int pageSize = 12,
            string sort = "price_asc",
            decimal? min = null,
            decimal? max = null,
            int? brandId = null,
            int? tagId = null,
            int? sizeId = null,
            int? colorId = null,
            string q = null,
            int? categoryId = null
        )
        {
            // Base query
            var query = db.PRODUCTS.AsQueryable();

            // Text search
            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                query = query.Where(p => p.PRODUCT_NAME.Contains(term));
            }

            // Brand filter
            if (brandId.HasValue)
                query = query.Where(p => p.BRAND_ID == brandId.Value);

            // Tag filter
            if (tagId.HasValue)
                query = query.Where(p => p.TAGS.Any(t => t.TAG_ID == tagId.Value));

            // Size/color filter from variants
            if (sizeId.HasValue)
                query = query.Where(p => p.PRODUCT_VARIANTS.Any(v => v.SIZE_ID == sizeId.Value));
            if (colorId.HasValue)
                query = query.Where(p => p.PRODUCT_VARIANTS.Any(v => v.COLOR_ID == colorId.Value));

            // Category filter
            if (categoryId.HasValue)
            {
                var selectedCat = db.CATEGORIES.FirstOrDefault(c => c.CATEGORY_ID == categoryId.Value);

                if (selectedCat != null)
                {
                    if (selectedCat.PARENT_ID == null)
                    {
                        query = query.Where(p =>
                            p.CATEGORY_ID.HasValue &&
                            (
                                p.CATEGORY_ID.Value == categoryId.Value ||
                                (p.CATEGORIES != null && p.CATEGORIES.PARENT_ID == categoryId.Value)
                            )
                        );
                    }
                    else
                    {
                        query = query.Where(p => p.CATEGORY_ID.HasValue && p.CATEGORY_ID.Value == categoryId.Value);
                    }
                }
            }

            // Price filter theo giá biến thể
            if (min.HasValue || max.HasValue)
            {
                query = query.Where(p =>
                    p.PRODUCT_VARIANTS.Any(v =>
                        (!min.HasValue || v.PRICE >= min.Value) &&
                        (!max.HasValue || v.PRICE <= max.Value)
                    )
                );
            }

            // Sort
            switch ((sort ?? "price_asc").ToLower())
            {
                case "price_desc":
                    query = query
                        .OrderByDescending(p => p.PRODUCT_VARIANTS.Min(v => (decimal?)v.PRICE) ?? 0m)
                        .ThenByDescending(p => p.CREATED_AT);
                    break;
                case "newest":
                    query = query.OrderByDescending(p => p.CREATED_AT);
                    break;
                default: // price_asc
                    query = query
                        .OrderBy(p => p.PRODUCT_VARIANTS.Min(v => (decimal?)v.PRICE) ?? 0m)
                        .ThenByDescending(p => p.CREATED_AT);
                    break;
            }

            // Pagination
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 12;

            var totalItems = query.Count();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            if (totalPages == 0) totalPages = 1;
            if (page > totalPages) page = totalPages;

            var products = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Lấy list ID wishlist (user hoặc guest)
            var likedProductIds = GetWishlistProductIds();

            var productItems = products.Select(p =>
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

            var priceRanges = new List<Tuple<string, decimal?, decimal?>>
            {
                Tuple.Create("0₫ - 500.000₫",        (decimal?)0m,        (decimal?)500_000m),
                Tuple.Create("500.000₫ - 1.000.000₫",(decimal?)500_000m,  (decimal?)1_000_000m),
                Tuple.Create("1.000.000₫ - 2.000.000₫",(decimal?)1_000_000m,(decimal?)2_000_000m),
                Tuple.Create("2.000.000₫ - 3.000.000₫",(decimal?)2_000_000m,(decimal?)3_000_000m),
                Tuple.Create("3.000.000₫ - 5.000.000₫",(decimal?)3_000_000m,(decimal?)5_000_000m),
                Tuple.Create("5.000.000₫+",          (decimal?)5_000_000m,(decimal?)null)
            };

            var sidebar = new SidebarView
            {
                Brands = db.BRANDS.OrderBy(b => b.BRAND_NAME).ToList(),
                Tags = db.TAGS.OrderBy(t => t.TAG_NAME).ToList(),
                Sizes = db.SIZES.OrderBy(s => s.SIZE_NAME).ToList(),
                Colors = db.COLORS.OrderBy(c => c.COLOR_NAME).ToList(),
                Categories = db.CATEGORIES
                               .Where(c => c.PARENT_ID == null)
                               .OrderBy(c => c.CATEGORY_NAME)
                               .ToList(),
                PriceRanges = priceRanges,

                Page = page,
                PageSize = pageSize,
                Sort = sort,
                Min = min,
                Max = max,
                BrandId = brandId,
                TagId = tagId,
                SizeId = sizeId,
                ColorId = colorId,
                CategoryId = categoryId,
                Q = q
            };

            var model = new ProductsView
            {
                Products = productItems,
                TotalItems = totalItems,
                TotalPages = totalPages,
                Page = page,
                PageSize = pageSize,
                Sort = sort,
                Min = min,
                Max = max,
                BrandId = brandId,
                TagId = tagId,
                SizeId = sizeId,
                ColorId = colorId,
                CategoryId = categoryId,
                Q = q,
                Sidebar = sidebar
            };

            return View(model);
        }

        public ActionResult Details(int id)
        {
            // Load sản phẩm + navigation
            var product = db.PRODUCTS
                .Include("PRODUCT_IMAGES")
                .Include("PRODUCT_VARIANTS.SIZES")
                .Include("PRODUCT_VARIANTS.COLORS")
                .Include("PRODUCT_REVIEWS")
                .Include("CATEGORIES")
                .Include("TAGS")
                .FirstOrDefault(p => p.PRODUCT_ID == id);

            if (product == null)
                return HttpNotFound();

            var images = product.PRODUCT_IMAGES
                .OrderByDescending(i => i.IS_THUMBNAIL ?? false)
                .ThenBy(i => i.IMAGE_ID)
                .ToList();

            var variants = product.PRODUCT_VARIANTS
                .OrderBy(v => v.PRICE)
                .ToList();

            var defaultVariant = variants.FirstOrDefault();

            var uniqueSizes = variants
                .Where(v => v.SIZES != null)
                .GroupBy(v => v.SIZES.SIZE_ID)
                .Select(g => g.First().SIZES)
                .OrderBy(s => s.SIZE_NAME)
                .ToList();

            var uniqueColors = variants
                .Where(v => v.COLORS != null)
                .GroupBy(v => v.COLORS.COLOR_ID)
                .Select(g => g.First().COLORS)
                .OrderBy(c => c.COLOR_NAME)
                .ToList();

            var reviews = product.PRODUCT_REVIEWS
                .OrderByDescending(r => r.CREATED_AT)
                .ToList();

            double averageRating = 0;
            if (reviews.Any())
            {
                averageRating = reviews.Average(r => r.RATING);
            }
            else if (product.RATING.HasValue)
            {
                averageRating = (double)product.RATING.Value;
            }

            // Map cho JS: key "sizeId-colorId"
            var variantsMap = new Dictionary<string, ProductDetailsView.VariantClientDto>();
            foreach (var v in variants)
            {
                var sizeId = v.SIZE_ID ?? 0;
                var colorId = v.COLOR_ID ?? 0;
                var key = $"{sizeId}-{colorId}";

                var priceText = string.Format("{0:N0} VNĐ", v.PRICE);

                variantsMap[key] = new ProductDetailsView.VariantClientDto
                {
                    Id = v.VARIANT_ID,
                    PriceText = priceText,
                    Sku = v.SKU ?? "N/A",
                    Stock = v.STOCK
                };
            }

            // Lấy wishlist IDs (user hoặc guest)
            var likedProductIds = GetWishlistProductIds();

            // Sản phẩm liên quan (cùng category, khác id, lấy tối đa 4 cái)
            var relatedQuery = db.PRODUCTS.AsQueryable();
            if (product.CATEGORY_ID.HasValue)
            {
                var catId = product.CATEGORY_ID.Value;
                relatedQuery = relatedQuery.Where(p =>
                    p.PRODUCT_ID != product.PRODUCT_ID &&
                    p.CATEGORY_ID == catId);
            }
            else
            {
                relatedQuery = relatedQuery.Where(p => p.PRODUCT_ID != product.PRODUCT_ID);
            }

            var relatedProducts = relatedQuery
                .OrderByDescending(p => p.CREATED_AT)
                .Take(4)
                .ToList();

            var relatedItems = relatedProducts.Select(p =>
            {
                var thumb = p.PRODUCT_IMAGES?
                               .FirstOrDefault(i => i.IS_THUMBNAIL == true)
                           ?? p.PRODUCT_IMAGES?
                               .FirstOrDefault();

                var imgUrl = thumb?.IMAGE_URL ?? "/dist/img/product/product-1.jpg";
                var price = p.PRODUCT_VARIANTS?
                                .OrderBy(v => v.PRICE)
                                .FirstOrDefault()?.PRICE ?? 0m;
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
                    IsInWishlist = likedProductIds.Contains(p.PRODUCT_ID)
                };
            }).ToList();

            var model = new ProductDetailsView
            {
                Product = product,
                Images = images,
                Variants = variants,
                DefaultVariant = defaultVariant,
                UniqueSizes = uniqueSizes,
                UniqueColors = uniqueColors,
                Reviews = reviews,
                AverageRating = averageRating,
                VariantsMap = variantsMap,
                RelatedProducts = relatedItems,
                IsInWishlist = likedProductIds.Contains(product.PRODUCT_ID)
            };

            // ➜ Truyền sẵn thông tin user cho view
            if (CurrentUser != null)
            {
                ViewBag.ReviewName = (CurrentUser.FIRST_NAME + " " + CurrentUser.LAST_NAME).Trim();
                ViewBag.ReviewEmail = CurrentUser.EMAIL;
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddReview(int product_id, int rating, string comment, string review_name, string review_email)
        {
            var product = db.PRODUCTS.FirstOrDefault(p => p.PRODUCT_ID == product_id);
            if (product == null)
                return HttpNotFound();

            if (rating < 1 || rating > 5 || string.IsNullOrWhiteSpace(comment))
            {
                TempData["Error"] = "Vui lòng nhập đầy đủ thông tin đánh giá.";
                return RedirectToAction("Details", new { id = product_id });
            }

            // Nếu user đăng nhập thì dùng thông tin user
            if (CurrentUser != null)
            {
                review_name = (CurrentUser.FIRST_NAME + " " + CurrentUser.LAST_NAME).Trim();
                review_email = CurrentUser.EMAIL;
            }

            var review = new PRODUCT_REVIEWS
            {
                PRODUCT_ID = product_id,
                USER_ID = CurrentUser?.USER_ID,
                RATING = rating,
                COMMENT = comment,
                REVIEW_NAME = review_name,
                REVIEW_EMAIL = review_email,
                CREATED_AT = DateTime.Now
            };

            db.PRODUCT_REVIEWS.Add(review);
            db.SaveChanges();

            TempData["Success"] = "Cảm ơn bạn đã đánh giá sản phẩm!";
            return RedirectToAction("Details", new { id = product_id });
        }

        public ActionResult Sidebar()
        {
            var priceRanges = new List<Tuple<string, decimal?, decimal?>>
            {
                Tuple.Create("0₫ - 500.000₫",        (decimal?)0m,        (decimal?)500_000m),
                Tuple.Create("500.000₫ - 1.000.000₫",(decimal?)500_000m,  (decimal?)1_000_000m),
                Tuple.Create("1.000.000₫ - 2.000.000₫",(decimal?)1_000_000m,(decimal?)2_000_000m),
                Tuple.Create("2.000.000₫ - 3.000.000₫",(decimal?)2_000_000m,(decimal?)3_000_000m),
                Tuple.Create("3.000.000₫ - 5.000.000₫",(decimal?)3_000_000m,(decimal?)5_000_000m),
                Tuple.Create("5.000.000₫+",          (decimal?)5_000_000m,(decimal?)null)
            };

            var sidebar = new SidebarView
            {
                Brands = db.BRANDS.OrderBy(b => b.BRAND_NAME).ToList(),
                Tags = db.TAGS.OrderBy(t => t.TAG_NAME).ToList(),
                Sizes = db.SIZES.OrderBy(s => s.SIZE_NAME).ToList(),
                Colors = db.COLORS.OrderBy(c => c.COLOR_NAME).ToList(),
                Categories = db.CATEGORIES
                               .Where(c => c.PARENT_ID == null)
                               .OrderBy(c => c.CATEGORY_NAME)
                               .ToList(),
                PriceRanges = priceRanges
            };

            return PartialView("_Sidebar", sidebar);
        }
    }
}