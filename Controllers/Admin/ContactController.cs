using System;
using System.Linq;
using System.Web.Mvc;
using malefashion.Models;

namespace malefashion.Controllers.Admin
{
    public class ContactController : AdminBaseController
    {
        private malefashionEntities db = new malefashionEntities();

        // GET: Admin/Contact
        public ActionResult Index(string status = "", string search = "")
        {
            var q = db.CONTACTS.AsQueryable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                status = status.Trim().ToLower();
                q = q.Where(c => c.STATUS.ToLower() == status);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                q = q.Where(c =>
                    (c.NAME != null && c.NAME.ToLower().Contains(s)) ||
                    (c.EMAIL != null && c.EMAIL.ToLower().Contains(s))
                );
            }

            ViewBag.Status = status;
            ViewBag.Search = search;

            var contacts = q.OrderByDescending(c => c.CONTACT_ID).ToList();
            return View(contacts);
        }

        // GET: Admin/Contact/Show/5
        public ActionResult Show(int id)
        {
            var c = db.CONTACTS.Find(id);
            if (c == null)
            {
                ViewBag.Error = "Không tìm thấy liên hệ.";
                // Hiển thị lại danh sách kèm thông báo
                var contacts = db.CONTACTS.OrderByDescending(x => x.CONTACT_ID).ToList();
                return View("Index", contacts);
            }
            return View(c);
        }

        // GET: Admin/Contact/Edit/5
        public ActionResult Edit(int id)
        {
            var c = db.CONTACTS.Find(id);
            if (c == null)
            {
                ViewBag.Error = "Không tìm thấy liên hệ.";
                var contacts = db.CONTACTS.OrderByDescending(x => x.CONTACT_ID).ToList();
                return View("Index", contacts);
            }
            return View(c);
        }

        // POST: Admin/Contact/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(int CONTACT_ID, string STATUS)
        {
            var c = db.CONTACTS.Find(CONTACT_ID);
            if (c == null)
            {
                ViewBag.Error = "Không tìm thấy liên hệ.";
                var contacts = db.CONTACTS.OrderByDescending(x => x.CONTACT_ID).ToList();
                return View("Index", contacts);
            }

            if (!string.IsNullOrWhiteSpace(STATUS))
            {
                c.STATUS = STATUS;
                db.SaveChanges();
                ViewBag.Success = "Đã cập nhật trạng thái liên hệ.";
            }
            else
            {
                ViewBag.Error = "Trạng thái không hợp lệ.";
            }

            // Trả về trang chi tiết để giữ ViewBag
            return View("Show", c);
        }

        // POST: Admin/Contact/Destroy/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Destroy(int id)
        {
            var c = db.CONTACTS.Find(id);
            if (c == null)
            {
                ViewBag.Error = "Không tìm thấy liên hệ.";
                var contactsNotFound = db.CONTACTS.OrderByDescending(x => x.CONTACT_ID).ToList();
                return View("Index", contactsNotFound);
            }

            db.CONTACTS.Remove(c);
            db.SaveChanges();
            ViewBag.Success = "Đã xóa liên hệ.";

            // Trả về danh sách kèm thông báo
            var contacts = db.CONTACTS.OrderByDescending(x => x.CONTACT_ID).ToList();
            return View("Index", contacts);
        }

        // GET: Admin/Contact/Delete/5 (Xác nhận xóa)
        public ActionResult Delete(int id)
        {
            var c = db.CONTACTS.Find(id);
            if (c == null)
            {
                ViewBag.Error = "Không tìm thấy liên hệ.";
                var contacts = db.CONTACTS.OrderByDescending(x => x.CONTACT_ID).ToList();
                return View("Index", contacts);
            }
            return View(c);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}