using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using malefashion.Models;

namespace malefashion.Controllers.Admin
{
    public class CategoryController : AdminBaseController
    {
        private malefashionEntities db = new malefashionEntities();

        public ActionResult Index(string parent_search = "", string child_search = "", int? parent_id = null)
        {
            var viewModel = new CategoryViewModel();

            var parentQuery = db.CATEGORIES.Where(c => c.PARENT_ID == null);
            if (!string.IsNullOrEmpty(parent_search))
            {
                parentQuery = parentQuery.Where(c => c.CATEGORY_NAME.Contains(parent_search));
            }
            viewModel.ParentCategories = parentQuery.OrderBy(c => c.CATEGORY_ID).ToList();

            var childQuery = db.CATEGORIES.Where(c => c.PARENT_ID != null);
            if (!string.IsNullOrEmpty(child_search))
            {
                childQuery = childQuery.Where(c => c.CATEGORY_NAME.Contains(child_search));
            }
            if (parent_id.HasValue)
            {
                childQuery = childQuery.Where(c => c.PARENT_ID == parent_id);
            }

            viewModel.ChildCategories = childQuery.Include(c => c.CATEGORIES1).OrderBy(c => c.CATEGORY_ID).ToList();

            return View(viewModel);
        }

        // POST: Admin/Category/Store
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Store(CATEGORIES category)
        {
            if (string.IsNullOrWhiteSpace(category.CATEGORY_NAME))
            {
                ViewBag.Error = "Tên danh mục không được để trống";
                return RedirectToAction("Index");
            }

            if (category.PARENT_ID == 0) category.PARENT_ID = null;

            db.CATEGORIES.Add(category);
            db.SaveChanges();

            ViewBag.Success = "Thêm danh mục thành công!";
            return RedirectToAction("Index");
        }

        // GET: Admin/Category/Edit/{id}
        public ActionResult Edit(int id)
        {
            var category = db.CATEGORIES.Find(id);
            if (category == null)
            {
                ViewBag.Error = "Không tìm thấy danh mục.";
                return RedirectToAction("Index");
            }

            var viewModel = new CategoryViewModel
            {
                Category = category,
                ParentCategories = db.CATEGORIES.Where(c => c.PARENT_ID == null).OrderBy(c => c.CATEGORY_ID).ToList(),
                ChildCategories = db.CATEGORIES.Where(c => c.PARENT_ID != null).OrderBy(c => c.CATEGORY_ID).ToList(),
                CategoryList = db.CATEGORIES.OrderBy(c => c.CATEGORY_ID).ToList()
            };

            return PartialView("Edit", viewModel);
        }

        // POST: Admin/Category/Update
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Update(CATEGORIES category)
        {
            var existingCat = db.CATEGORIES.Find(category.CATEGORY_ID);
            if (existingCat != null)
            {
                existingCat.CATEGORY_NAME = category.CATEGORY_NAME;

                if (category.PARENT_ID == 0) existingCat.PARENT_ID = null;
                else existingCat.PARENT_ID = category.PARENT_ID;

                if (existingCat.PARENT_ID == existingCat.CATEGORY_ID)
                {
                    ViewBag.Error = "Không thể chọn chính danh mục này làm cha.";
                    return RedirectToAction("Index");
                }

                db.SaveChanges();
                ViewBag.Success = "Cập nhật thành công!";
            }
            else
            {
                ViewBag.Error = "Không tìm thấy danh mục.";
            }
            return RedirectToAction("Index");
        }

        // POST: Admin/Category/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            var cat = db.CATEGORIES.Find(id);
            if (cat != null)
            {
                if (cat.CATEGORIES1.Any())
                {
                    ViewBag.Error = "Không thể xóa: Danh mục này đang chứa danh mục con.";
                    return RedirectToAction("Index");
                }
                if (cat.PRODUCTS.Any())
                {
                    ViewBag.Error = "Không thể xóa: Danh mục này đang chứa sản phẩm.";
                    return RedirectToAction("Index");
                }

                db.CATEGORIES.Remove(cat);
                db.SaveChanges();
                ViewBag.Success = "Xóa thành công!";
            }
            return RedirectToAction("Index");
        }
    }
}