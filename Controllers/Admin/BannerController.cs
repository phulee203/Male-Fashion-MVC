using System;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using malefashion.Models;
using System.Text.RegularExpressions;

namespace malefashion.Controllers.Admin
{
    public class BannerController : AdminBaseController
    {
        private malefashionEntities db = new malefashionEntities();

        // GET: Admin/Banner
        public ActionResult Index()
        {
            var banners = db.BANNERS.OrderByDescending(b => b.BANNER_ID).ToList();
            ViewBag.Categories = db.CATEGORIES.OrderBy(c => c.CATEGORY_NAME).ToList();
            return View(banners);
        }

        // GET: Admin/Banner/Create
        public ActionResult Create()
        {
            ViewBag.Categories = db.CATEGORIES.OrderBy(c => c.CATEGORY_NAME).ToList();
            return View();
        }

        // POST: Admin/Banner/Store
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Store(BANNERS banner, HttpPostedFileBase IMAGE_URL)
        {
            if (string.IsNullOrWhiteSpace(banner.POSITION))
            {
                TempData["error"] = "Vị trí (POSITION) bắt buộc.";
                return RedirectToAction("Create");
            }

            if (IMAGE_URL != null && IMAGE_URL.ContentLength > 0)
            {
                var uploads = Server.MapPath("~/Uploads/Banners");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

                var ext = Path.GetExtension(IMAGE_URL.FileName);
                var baseName = Slugify(banner.TITLE ?? "banner");
                var stamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                var fileName = $"{baseName}-{stamp}{ext}";
                var path = Path.Combine(uploads, fileName);
                IMAGE_URL.SaveAs(path);
                banner.IMAGE_URL = Url.Content("~/Uploads/Banners/" + fileName);
            }

            banner.DISPLAY_ORDER = banner.DISPLAY_ORDER ?? 0;
            banner.IS_ACTIVE = banner.IS_ACTIVE ?? true;

            db.BANNERS.Add(banner);
            db.SaveChanges();
            TempData["success"] = "Đã thêm banner.";
            return RedirectToAction("Index");
        }

        // GET: Admin/Banner/Edit/5
        public ActionResult Edit(int id)
        {
            var b = db.BANNERS.Find(id);
            if (b == null)
            {
                TempData["error"] = "Không tìm thấy banner.";
                return RedirectToAction("Index");
            }
            ViewBag.Categories = db.CATEGORIES.OrderBy(c => c.CATEGORY_NAME).ToList();
            return View(b);
        }

        // POST: Admin/Banner/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(BANNERS banner, HttpPostedFileBase IMAGE_URL)
        {
            var old = db.BANNERS.Find(banner.BANNER_ID);
            if (old == null)
            {
                TempData["error"] = "Không tìm thấy banner.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(banner.POSITION))
            {
                TempData["error"] = "Vị trí (POSITION) bắt buộc.";
                return RedirectToAction("Edit", new { id = banner.BANNER_ID });
            }

            if (IMAGE_URL != null && IMAGE_URL.ContentLength > 0)
            {
                // Xóa file cũ nếu có
                if (!string.IsNullOrEmpty(old.IMAGE_URL))
                {
                    var oldPath = Server.MapPath(old.IMAGE_URL);
                    if (System.IO.File.Exists(oldPath))
                    {
                        try { System.IO.File.Delete(oldPath); } catch { /* ignore */ }
                    }
                }

                var uploads = Server.MapPath("~/Uploads/Banners");
                if (!Directory.Exists(uploads)) Directory.CreateDirectory(uploads);

                var ext = Path.GetExtension(IMAGE_URL.FileName);
                var baseName = Slugify(banner.TITLE ?? old.TITLE ?? "banner");
                var stamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                var fileName = $"{baseName}-{stamp}{ext}";
                var path = Path.Combine(uploads, fileName);
                IMAGE_URL.SaveAs(path);
                old.IMAGE_URL = Url.Content("~/Uploads/Banners/" + fileName);
            }

            old.TITLE = banner.TITLE;
            old.SUBTITLE = banner.SUBTITLE;
            old.LINK_URL = banner.LINK_URL;
            old.CATEGORY_ID = banner.CATEGORY_ID;
            old.POSITION = banner.POSITION;
            old.DISPLAY_ORDER = banner.DISPLAY_ORDER ?? 0;
            old.IS_ACTIVE = banner.IS_ACTIVE ?? old.IS_ACTIVE;

            db.SaveChanges();
            TempData["success"] = "Đã cập nhật banner.";
            return RedirectToAction("Index");
        }

        // Helper tạo slug an toàn cho tên file
        private string Slugify(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return "file";
            var s = input.ToLower().Trim();
            s = Regex.Replace(s, @"\s+", "-");
            s = Regex.Replace(s, @"[^a-z0-9\-]+", "");
            s = Regex.Replace(s, @"-+", "-");
            return s.Trim('-');
        }

        // GET: Admin/Banner/Delete/5 (Xác nhận xóa)
        public ActionResult Delete(int id)
        {
            var b = db.BANNERS.Find(id);
            if (b == null)
            {
                TempData["error"] = "Không tìm thấy banner.";
                return RedirectToAction("Index");
            }
            return View(b);
        }

        // POST: Admin/Banner/Destroy/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Destroy(int id)
        {
            var b = db.BANNERS.Find(id);
            if (b == null)
            {
                TempData["error"] = "Không tìm thấy banner.";
                return RedirectToAction("Index");
            }
            db.BANNERS.Remove(b);
            db.SaveChanges();
            TempData["success"] = "Đã xóa banner.";
            return RedirectToAction("Index");
        }
        
        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}