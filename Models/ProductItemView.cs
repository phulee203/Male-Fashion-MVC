using System;
using System.Collections.Generic;

namespace malefashion.Models
{
    public class ProductItemView
    {
        public int ProductId { get; set; }
        public string Name { get; set; }

        public bool IsNewArrival { get; set; }
        public bool IsHotSale { get; set; }
        public bool IsBestSeller { get; set; }
        public bool IsInWishlist { get; set; }

        public string ImageUrl { get; set; }
        public decimal Price { get; set; }  
        public int Rating { get; set; }

        public List<string> Colors { get; set; } = new List<string>();

        public int VariantId { get; set; }
    }
}