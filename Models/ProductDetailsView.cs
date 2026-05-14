using System;
using System.Collections.Generic;

namespace malefashion.Models
{
    public class ProductDetailsView
    {
        public PRODUCTS Product { get; set; }
        public IEnumerable<PRODUCT_IMAGES> Images { get; set; }
        public IEnumerable<PRODUCT_VARIANTS> Variants { get; set; }
        public PRODUCT_VARIANTS DefaultVariant { get; set; }
        public IEnumerable<SIZES> UniqueSizes { get; set; }
        public IEnumerable<COLORS> UniqueColors { get; set; }
        public IEnumerable<PRODUCT_REVIEWS> Reviews { get; set; }
        public double AverageRating { get; set; }
        public Dictionary<string, ProductDetailsView.VariantClientDto> VariantsMap { get; set; }
        public IEnumerable<ProductItemView> RelatedProducts { get; set; }
        public bool IsInWishlist { get; set; }

        public class VariantClientDto
        {
            public int Id { get; set; }
            public string PriceText { get; set; }  // Ví dụ: "350.000 VNĐ"
            public string Sku { get; set; }
            public int Stock { get; set; }
        }
    }
}