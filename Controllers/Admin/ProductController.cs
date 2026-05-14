using System;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using malefashion.Models;
using System.Text.RegularExpressions;

namespace malefashion.Controllers.Admin
{
    public class ProductController : AdminBaseController
    {
        private malefashionEntities db = new malefashionEntities();

        #region LIST + SEARCH
        // GET: Admin/Product
        public ActionResult Index(string search)
        {
            var viewModel = new ProductsViewModel();

            // 1. Query Products
            var query = db.PRODUCTS.Include(p => p.CATEGORIES).Include(p => p.BRANDS);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var lowered = search.ToLower().Trim();
                query = query.Where(p => p.PRODUCT_NAME.ToLower().Contains(lowered));
                viewModel.Search = search;
            }
            viewModel.Products = query.OrderByDescending(p => p.PRODUCT_ID).ToList();

            // 2. Query Lists for dropdowns
            viewModel.Categories = db.CATEGORIES.OrderBy(c => c.CATEGORY_NAME).ToList();
            viewModel.Brands = db.BRANDS.OrderBy(b => b.BRAND_NAME).ToList();

            return View(viewModel);
        }
        #endregion

        #region PRODUCT CRUD

        public ActionResult CreateProduct()
        {
            var viewModel = new ProductsViewModel();
            viewModel.Categories = db.CATEGORIES.OrderBy(c => c.CATEGORY_NAME).ToList();
            viewModel.Brands = db.BRANDS.OrderBy(b => b.BRAND_NAME).ToList();
            viewModel.Product = new PRODUCTS();
            return View(viewModel);
        }

        [HttpPost]
        [ValidateInput(false)]
        [ValidateAntiForgeryToken]
        public ActionResult Store(PRODUCTS product)
        {
            if (string.IsNullOrWhiteSpace(product.PRODUCT_NAME))
            {
                ViewBag.Error = "Tên sản phẩm không được để trống.";

                // --- RELOAD DATA FOR INDEX ---
                var viewModel = new ProductsViewModel();
                var query = db.PRODUCTS.Include(p => p.CATEGORIES).Include(p => p.BRANDS);
                viewModel.Products = query.OrderByDescending(p => p.PRODUCT_ID).ToList();
                viewModel.Categories = db.CATEGORIES.OrderBy(c => c.CATEGORY_NAME).ToList();
                viewModel.Brands = db.BRANDS.OrderBy(b => b.BRAND_NAME).ToList();
                return View("Index", viewModel);
                // -----------------------------
            }

            product.IS_NEW_ARRIVAL = product.IS_NEW_ARRIVAL ?? false;
            product.IS_HOT_SALE = product.IS_HOT_SALE ?? false;
            product.IS_BEST_SELLER = product.IS_BEST_SELLER ?? false;

            if (product.CATEGORY_ID == 0) product.CATEGORY_ID = null;
            if (product.BRAND_ID == 0) product.BRAND_ID = null;

            product.CREATED_AT = DateTime.Now;

            db.PRODUCTS.Add(product);
            db.SaveChanges();

            ViewBag.Success = "Thêm sản phẩm thành công!";

            // --- RELOAD DATA FOR INDEX ---
            var vmSuccess = new ProductsViewModel();
            var qSuccess = db.PRODUCTS.Include(p => p.CATEGORIES).Include(p => p.BRANDS);
            vmSuccess.Products = qSuccess.OrderByDescending(p => p.PRODUCT_ID).ToList();
            vmSuccess.Categories = db.CATEGORIES.OrderBy(c => c.CATEGORY_NAME).ToList();
            vmSuccess.Brands = db.BRANDS.OrderBy(b => b.BRAND_NAME).ToList();
            return View("Index", vmSuccess);
            // -----------------------------
        }

        public ActionResult EditProduct(int id)
        {
            var p = db.PRODUCTS.Find(id);
            if (p == null)
            {
                ViewBag.Error = "Không tìm thấy sản phẩm.";
                return RedirectToAction("Index"); // Redirect tạm nếu không tìm thấy để tránh lỗi
            }

            var viewModel = new ProductsViewModel();
            viewModel.Product = p;
            viewModel.Categories = db.CATEGORIES.OrderBy(c => c.CATEGORY_NAME).ToList();
            viewModel.Brands = db.BRANDS.OrderBy(b => b.BRAND_NAME).ToList();

            return View(viewModel);
        }

        [HttpPost]
        [ValidateInput(false)]
        [ValidateAntiForgeryToken]
        public ActionResult EditProduct(PRODUCTS product)
        {
            var existing = db.PRODUCTS.Find(product.PRODUCT_ID);
            if (existing == null)
            {
                ViewBag.Error = "Không tìm thấy sản phẩm.";

                // --- RELOAD DATA FOR INDEX ---
                var viewModel = new ProductsViewModel();
                var query = db.PRODUCTS.Include(p => p.CATEGORIES).Include(p => p.BRANDS);
                viewModel.Products = query.OrderByDescending(p => p.PRODUCT_ID).ToList();
                viewModel.Categories = db.CATEGORIES.OrderBy(c => c.CATEGORY_NAME).ToList();
                viewModel.Brands = db.BRANDS.OrderBy(b => b.BRAND_NAME).ToList();
                return View("Index", viewModel);
                // -----------------------------
            }

            existing.PRODUCT_NAME = product.PRODUCT_NAME;
            existing.CATEGORY_ID = (product.CATEGORY_ID == 0) ? null : product.CATEGORY_ID;
            existing.BRAND_ID = (product.BRAND_ID == 0) ? null : product.BRAND_ID;
            existing.SHORT_DESCRIPTION = product.SHORT_DESCRIPTION;
            existing.DESCRIPTION = product.DESCRIPTION;
            existing.IS_NEW_ARRIVAL = product.IS_NEW_ARRIVAL ?? false;
            existing.IS_HOT_SALE = product.IS_HOT_SALE ?? false;
            existing.IS_BEST_SELLER = product.IS_BEST_SELLER ?? false;

            db.SaveChanges();

            ViewBag.Success = "Cập nhật sản phẩm thành công!";

            // --- RELOAD DATA FOR INDEX ---
            var vmSuccess = new ProductsViewModel();
            var qSuccess = db.PRODUCTS.Include(p => p.CATEGORIES).Include(p => p.BRANDS);
            vmSuccess.Products = qSuccess.OrderByDescending(p => p.PRODUCT_ID).ToList();
            vmSuccess.Categories = db.CATEGORIES.OrderBy(c => c.CATEGORY_NAME).ToList();
            vmSuccess.Brands = db.BRANDS.OrderBy(b => b.BRAND_NAME).ToList();
            return View("Index", vmSuccess);
            // -----------------------------
        }

        public ActionResult DeleteProduct(int id)
        {
            var p = db.PRODUCTS.Find(id);
            if (p == null)
            {
                ViewBag.Error = "Không tìm thấy sản phẩm.";
                return RedirectToAction("Index");
            }

            var viewModel = new ProductsViewModel();
            viewModel.Product = p;
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Destroy(int id)
        {
            var product = db.PRODUCTS.Find(id);
            if (product == null)
            {
                ViewBag.Error = "Không tìm thấy sản phẩm.";
            }
            else
            {
                db.PRODUCTS.Remove(product);
                db.SaveChanges();
                ViewBag.Success = "Xóa sản phẩm thành công!";
            }

            // --- RELOAD DATA FOR INDEX ---
            var viewModel = new ProductsViewModel();
            var query = db.PRODUCTS.Include(p => p.CATEGORIES).Include(p => p.BRANDS);
            viewModel.Products = query.OrderByDescending(p => p.PRODUCT_ID).ToList();
            viewModel.Categories = db.CATEGORIES.OrderBy(c => c.CATEGORY_NAME).ToList();
            viewModel.Brands = db.BRANDS.OrderBy(b => b.BRAND_NAME).ToList();
            return View("Index", viewModel);
            // -----------------------------
        }

        #endregion

        #region IMAGES
        public ActionResult Images(int id)
        {
            var product = db.PRODUCTS.Find(id);
            if (product == null) { ViewBag.Error = "Không tìm thấy sản phẩm."; return RedirectToAction("Index"); }

            var viewModel = new ProductsViewModel();
            viewModel.Product = product;
            viewModel.Images = db.PRODUCT_IMAGES.Where(i => i.PRODUCT_ID == id).OrderBy(i => i.IMAGE_ID).ToList();

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UploadImage(int product_id, HttpPostedFileBase image, bool? is_thumbnail)
        {
            var product = db.PRODUCTS.Find(product_id);
            if (product != null && image != null && image.ContentLength > 0)
            {
                var uploads = Server.MapPath("~/Uploads/Products");
                if (!System.IO.Directory.Exists(uploads)) System.IO.Directory.CreateDirectory(uploads);

                var ext = System.IO.Path.GetExtension(image.FileName);
                var baseName = Slugify(product.PRODUCT_NAME ?? "product");
                var stamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                var fileName = $"{baseName}-{stamp}{ext}";
                var savePath = System.IO.Path.Combine(uploads, fileName);

                image.SaveAs(savePath);
                var url = Url.Content("~/Uploads/Products/" + fileName);

                var img = new PRODUCT_IMAGES
                {
                    PRODUCT_ID = product_id,
                    IMAGE_URL = url,
                    IS_THUMBNAIL = is_thumbnail == true
                };

                if (img.IS_THUMBNAIL == true)
                {
                    var currentThumbs = db.PRODUCT_IMAGES.Where(i => i.PRODUCT_ID == product_id && i.IS_THUMBNAIL == true).ToList();
                    foreach (var t in currentThumbs) t.IS_THUMBNAIL = false;
                }

                db.PRODUCT_IMAGES.Add(img);
                db.SaveChanges();
                ViewBag.Success = "Upload ảnh thành công.";
            }
            else
            {
                ViewBag.Error = (product == null) ? "Không tìm thấy sản phẩm." : "Chưa chọn file ảnh.";
            }

            // --- RELOAD DATA FOR IMAGES ---
            var viewModel = new ProductsViewModel();
            viewModel.Product = db.PRODUCTS.Find(product_id);
            if (viewModel.Product == null) return RedirectToAction("Index");
            viewModel.Images = db.PRODUCT_IMAGES.Where(i => i.PRODUCT_ID == product_id).OrderBy(i => i.IMAGE_ID).ToList();
            return View("Images", viewModel);
            // ------------------------------
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SetThumbnail(int image_id)
        {
            var img = db.PRODUCT_IMAGES.Find(image_id);
            if (img != null)
            {
                var productId = img.PRODUCT_ID;
                var all = db.PRODUCT_IMAGES.Where(i => i.PRODUCT_ID == productId).ToList();
                foreach (var i in all) i.IS_THUMBNAIL = false;

                img.IS_THUMBNAIL = true;
                db.SaveChanges();
                ViewBag.Success = "Đã đặt thumbnail.";

                // --- RELOAD DATA FOR IMAGES ---
                var viewModel = new ProductsViewModel();
                viewModel.Product = db.PRODUCTS.Find(productId);
                viewModel.Images = db.PRODUCT_IMAGES.Where(i => i.PRODUCT_ID == productId).OrderBy(i => i.IMAGE_ID).ToList();
                return View("Images", viewModel);
                // ------------------------------
            }

            ViewBag.Error = "Không tìm thấy ảnh.";
            return RedirectToAction("Index");
        }

        public ActionResult DeleteImageView(int image_id)
        {
            var img = db.PRODUCT_IMAGES.Find(image_id);
            if (img == null) { ViewBag.Error = "Không tìm thấy ảnh."; return RedirectToAction("Index"); }

            var viewModel = new ProductsViewModel();
            viewModel.Product = db.PRODUCTS.Find(img.PRODUCT_ID);
            viewModel.SelectedImage = img;

            return View("DeleteImage", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteImage(int image_id)
        {
            var img = db.PRODUCT_IMAGES.Find(image_id);
            if (img != null)
            {
                var productId = img.PRODUCT_ID;
                if (!string.IsNullOrEmpty(img.IMAGE_URL))
                {
                    var physical = Server.MapPath(img.IMAGE_URL);
                    if (System.IO.File.Exists(physical)) { try { System.IO.File.Delete(physical); } catch { } }
                }

                db.PRODUCT_IMAGES.Remove(img);
                db.SaveChanges();
                ViewBag.Success = "Xóa ảnh thành công.";

                // --- RELOAD DATA FOR IMAGES ---
                var viewModel = new ProductsViewModel();
                viewModel.Product = db.PRODUCTS.Find(productId);
                viewModel.Images = db.PRODUCT_IMAGES.Where(i => i.PRODUCT_ID == productId).OrderBy(i => i.IMAGE_ID).ToList();
                return View("Images", viewModel);
                // ------------------------------
            }

            ViewBag.Error = "Không tìm thấy ảnh.";
            return RedirectToAction("Index");
        }
        #endregion

        #region TAGS
        public ActionResult Tags(int id)
        {
            var product = db.PRODUCTS.Include(p => p.TAGS).FirstOrDefault(p => p.PRODUCT_ID == id);
            if (product == null) { ViewBag.Error = "Không tìm thấy sản phẩm."; return RedirectToAction("Index"); }

            var viewModel = new ProductsViewModel();
            viewModel.Product = product;
            viewModel.AllTags = db.TAGS.OrderBy(t => t.TAG_NAME).ToList();
            viewModel.CurrentTagIds = product.TAGS.Select(t => t.TAG_ID).ToList();

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveTags(int product_id, int[] tags)
        {
            var product = db.PRODUCTS.Include(p => p.TAGS).FirstOrDefault(p => p.PRODUCT_ID == product_id);
            if (product != null)
            {
                product.TAGS.Clear();
                if (tags != null && tags.Length > 0)
                {
                    var tagEntities = db.TAGS.Where(t => tags.Contains(t.TAG_ID)).ToList();
                    foreach (var t in tagEntities) product.TAGS.Add(t);
                }
                db.SaveChanges();
                ViewBag.Success = "Đã cập nhật Tags.";
            }
            else
            {
                ViewBag.Error = "Không tìm thấy sản phẩm.";
                return RedirectToAction("Index");
            }

            // --- RELOAD DATA FOR TAGS ---
            var viewModel = new ProductsViewModel();
            viewModel.Product = product; // EF đã track nên product chứa tags mới
            viewModel.AllTags = db.TAGS.OrderBy(t => t.TAG_NAME).ToList();
            viewModel.CurrentTagIds = product.TAGS.Select(t => t.TAG_ID).ToList();
            return View("Tags", viewModel);
            // ----------------------------
        }
        #endregion

        #region VARIANTS
        public ActionResult Variants(int id, int? editVariantId = null)
        {
            var product = db.PRODUCTS.Find(id);
            if (product == null) { ViewBag.Error = "Không tìm thấy sản phẩm."; return RedirectToAction("Index"); }

            var viewModel = new ProductsViewModel();
            viewModel.Product = product;
            viewModel.Variants = db.PRODUCT_VARIANTS.Include(v => v.SIZES).Include(v => v.COLORS)
                .Where(v => v.PRODUCT_ID == id).OrderBy(v => v.VARIANT_ID).ToList();
            viewModel.Sizes = db.SIZES.OrderBy(s => s.SIZE_NAME).ToList();
            viewModel.Colors = db.COLORS.OrderBy(c => c.COLOR_NAME).ToList();

            if (editVariantId.HasValue)
            {
                viewModel.SelectedVariant = db.PRODUCT_VARIANTS.Find(editVariantId.Value);
            }

            return View("Variants", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveVariant(PRODUCT_VARIANTS v)
        {
            if (db.PRODUCTS.Find(v.PRODUCT_ID) == null)
            {
                ViewBag.Error = "Không tìm thấy sản phẩm.";
                return RedirectToAction("Index");
            }

            if (v.PRICE < 0) v.PRICE = 0;
            if (v.STOCK < 0) v.STOCK = 0;

            if (v.VARIANT_ID == 0)
            {
                db.PRODUCT_VARIANTS.Add(v);
                db.SaveChanges();
                ViewBag.Success = "Đã thêm biến thể.";
            }
            else
            {
                var existing = db.PRODUCT_VARIANTS.Find(v.VARIANT_ID);
                if (existing != null)
                {
                    existing.SIZE_ID = v.SIZE_ID;
                    existing.COLOR_ID = v.COLOR_ID;
                    existing.SKU = v.SKU;
                    existing.PRICE = v.PRICE;
                    existing.STOCK = v.STOCK;
                    db.SaveChanges();
                    ViewBag.Success = "Đã cập nhật biến thể.";
                }
                else
                {
                    ViewBag.Error = "Không tìm thấy biến thể.";
                }
            }

            // --- RELOAD DATA FOR VARIANTS ---
            var productId = v.PRODUCT_ID;
            var viewModel = new ProductsViewModel();
            viewModel.Product = db.PRODUCTS.Find(productId);
            viewModel.Variants = db.PRODUCT_VARIANTS.Include(x => x.SIZES).Include(x => x.COLORS)
                .Where(x => x.PRODUCT_ID == productId).OrderBy(x => x.VARIANT_ID).ToList();
            viewModel.Sizes = db.SIZES.OrderBy(s => s.SIZE_NAME).ToList();
            viewModel.Colors = db.COLORS.OrderBy(c => c.COLOR_NAME).ToList();
            viewModel.SelectedVariant = null; // Reset form sửa về thêm mới
            return View("Variants", viewModel);
            // --------------------------------
        }

        public ActionResult DeleteVariantView(int id, int product_id)
        {
            var v = db.PRODUCT_VARIANTS
                .Include(x => x.SIZES)
                .Include(x => x.COLORS)
                .FirstOrDefault(x => x.VARIANT_ID == id && x.PRODUCT_ID == product_id);

            if (v == null) { ViewBag.Error = "Không tìm thấy biến thể."; return RedirectToAction("Variants", new { id = product_id }); }

            var viewModel = new ProductsViewModel();
            viewModel.Product = db.PRODUCTS.Find(product_id);
            viewModel.SelectedVariant = v;

            return View("DeleteVariant", viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteVariant(int id, int product_id)
        {
            var variant = db.PRODUCT_VARIANTS.Find(id);
            if (variant != null)
            {
                db.PRODUCT_VARIANTS.Remove(variant);
                db.SaveChanges();
                ViewBag.Success = "Đã xóa biến thể.";
            }
            else
            {
                ViewBag.Error = "Không tìm thấy biến thể.";
            }

            // --- RELOAD DATA FOR VARIANTS ---
            var viewModel = new ProductsViewModel();
            viewModel.Product = db.PRODUCTS.Find(product_id);
            viewModel.Variants = db.PRODUCT_VARIANTS.Include(x => x.SIZES).Include(x => x.COLORS)
                .Where(x => x.PRODUCT_ID == product_id).OrderBy(x => x.VARIANT_ID).ToList();
            viewModel.Sizes = db.SIZES.OrderBy(s => s.SIZE_NAME).ToList();
            viewModel.Colors = db.COLORS.OrderBy(c => c.COLOR_NAME).ToList();
            viewModel.SelectedVariant = null;
            return View("Variants", viewModel);
            // --------------------------------
        }
        #endregion

        // Helper tạo slug an toàn cho tên file (Cái này là logic xử lý chuỗi nên giữ lại private helper)
        private string Slugify(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "file";
            var s = input.ToLower().Trim();
            s = Regex.Replace(s, @"\s+", "-");
            s = Regex.Replace(s, @"[^a-z0-9\-]+", "");
            s = Regex.Replace(s, @"-+", "-");
            return s.Trim('-');
        }
    }
}