using System;
using System.Linq;
using System.Web.Mvc;
using malefashion.Models;

namespace malefashion.Controllers.Admin
{
    public class AttributeController : AdminBaseController
    {
        private malefashionEntities db = new malefashionEntities();

        // GET: Admin/Attribute
        public ActionResult Index()
        {
            return View();
        }

        // --- PARTIAL TABLES ---
        public PartialViewResult BrandTable(string brand_search)
        {
            var list = db.BRANDS.AsQueryable();
            if (!string.IsNullOrWhiteSpace(brand_search))
            {
                list = list.Where(b => b.BRAND_NAME.Contains(brand_search));
            }
            // Đã bỏ ViewBag.BrandSearch theo yêu cầu
            return PartialView(list.OrderBy(b => b.BRAND_NAME).ToList());
        }

        public PartialViewResult TagTable(string tag_search)
        {
            var list = db.TAGS.AsQueryable();
            if (!string.IsNullOrWhiteSpace(tag_search))
            {
                list = list.Where(t => t.TAG_NAME.Contains(tag_search));
            }
            return PartialView(list.OrderBy(t => t.TAG_NAME).ToList());
        }
        public PartialViewResult SizeTable(string size_search)
        {
            var list = db.SIZES.AsQueryable();
            if (!string.IsNullOrWhiteSpace(size_search))
            {
                list = list.Where(s => s.SIZE_NAME.Contains(size_search));
            }
            return PartialView(list.OrderBy(s => s.SIZE_NAME).ToList());
        }

        public PartialViewResult ColorTable(string color_search)
        {
            var list = db.COLORS.AsQueryable();
            if (!string.IsNullOrWhiteSpace(color_search))
            {
                list = list.Where(c => c.COLOR_NAME.Contains(color_search) || c.COLOR_CODE.Contains(color_search));
            }
            return PartialView(list.OrderBy(c => c.COLOR_NAME).ToList());
        }

        // --- CRUD ACTIONS ---

        #region BRAND CRUD
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult StoreBrand(BRANDS brand)
        {
            if (!string.IsNullOrWhiteSpace(brand.BRAND_NAME))
            {
                db.BRANDS.Add(brand);
                db.SaveChanges();
                ViewBag.Success = "Thêm thương hiệu thành công!";
            }
            else
            {
                ViewBag.Error = "Tên thương hiệu không được để trống";
            }
            return View("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateBrand(BRANDS brand)
        {
            var item = db.BRANDS.Find(brand.BRAND_ID);
            if (item != null)
            {
                item.BRAND_NAME = brand.BRAND_NAME;
                db.SaveChanges();
                ViewBag.Success = "Cập nhật thương hiệu thành công!";
            }
            return View("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteBrand(int id)
        {
            var item = db.BRANDS.Find(id);
            if (item != null)
            {
                if (item.PRODUCTS.Any())
                {
                    ViewBag.Error = "Không thể xóa: Thương hiệu này đang có sản phẩm.";
                    return View("Index");
                }
                db.BRANDS.Remove(item);
                db.SaveChanges();
                ViewBag.Success = "Xóa thành công!";
            }
            return View("Index");
        }
        #endregion

        #region TAG CRUD
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult StoreTag(TAGS tag)
        {
            if (!string.IsNullOrWhiteSpace(tag.TAG_NAME))
            {
                db.TAGS.Add(tag);
                db.SaveChanges();
                ViewBag.Success = "Thêm Tag thành công!";
            }
            return View("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateTag(TAGS tag)
        {
            var item = db.TAGS.Find(tag.TAG_ID);
            if (item != null)
            {
                item.TAG_NAME = tag.TAG_NAME;
                db.SaveChanges();
                ViewBag.Success = "Cập nhật Tag thành công!";
            }
            return View("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteTag(int id)
        {
            var item = db.TAGS.Find(id);
            if (item != null)
            {
                db.TAGS.Remove(item);
                db.SaveChanges();
                ViewBag.Success = "Xóa thành công!";
            }
            return View("Index");
        }
        #endregion

        #region SIZE CRUD
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult StoreSize(SIZES size)
        {
            if (!string.IsNullOrWhiteSpace(size.SIZE_NAME))
            {
                db.SIZES.Add(size);
                db.SaveChanges();
                ViewBag.Success = "Thêm Size thành công!";
            }
            return View("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateSize(SIZES size)
        {
            var item = db.SIZES.Find(size.SIZE_ID);
            if (item != null)
            {
                item.SIZE_NAME = size.SIZE_NAME;
                db.SaveChanges();
                ViewBag.Success = "Cập nhật Size thành công!";
            }
            return View("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteSize(int id)
        {
            var item = db.SIZES.Find(id);
            if (item != null)
            {
                db.SIZES.Remove(item);
                db.SaveChanges();
                ViewBag.Success = "Xóa thành công!";
            }
            return View("Index");
        }
        #endregion

        #region COLOR CRUD
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult StoreColor(COLORS color)
        {
            if (!string.IsNullOrWhiteSpace(color.COLOR_NAME))
            {
                db.COLORS.Add(color);
                db.SaveChanges();
                ViewBag.Success = "Thêm Màu thành công!";
            }
            return View("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateColor(COLORS color)
        {
            var item = db.COLORS.Find(color.COLOR_ID);
            if (item != null)
            {
                item.COLOR_NAME = color.COLOR_NAME;
                item.COLOR_CODE = color.COLOR_CODE;
                db.SaveChanges();
                ViewBag.Success = "Cập nhật Màu thành công!";
            }
            return View("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteColor(int id)
        {
            var item = db.COLORS.Find(id);
            if (item != null)
            {
                db.COLORS.Remove(item);
                db.SaveChanges();
                ViewBag.Success = "Xóa thành công!";
            }
            return View("Index");
        }
        #endregion

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}