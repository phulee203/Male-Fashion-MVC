using System.Collections.Generic;

namespace malefashion.Models
{
    public class ProductsViewModel
    {
        // --- CHUNG ---
        public PRODUCTS Product { get; set; }

        // --- PHẦN DANH SÁCH (INDEX) ---
        public List<PRODUCTS> Products { get; set; }
        public List<CATEGORIES> Categories { get; set; }
        public List<BRANDS> Brands { get; set; }
        public string Search { get; set; }

        // --- PHẦN ẢNH (IMAGES) ---
        public List<PRODUCT_IMAGES> Images { get; set; }
        public PRODUCT_IMAGES SelectedImage { get; set; } // Dùng cho màn hình xóa ảnh

        // --- PHẦN TAGS ---
        public List<TAGS> AllTags { get; set; }
        public List<int> CurrentTagIds { get; set; }

        // --- PHẦN BIẾN THỂ (VARIANTS) ---
        public List<PRODUCT_VARIANTS> Variants { get; set; }
        public List<SIZES> Sizes { get; set; }
        public List<COLORS> Colors { get; set; }
        public PRODUCT_VARIANTS SelectedVariant { get; set; } // Dùng cho form Sửa hoặc màn hình Xóa
    }
}