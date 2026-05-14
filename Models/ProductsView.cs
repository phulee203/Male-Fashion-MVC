using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace malefashion.Models
{
    public class ProductsView
    {
        public IEnumerable<ProductItemView> Products { get; set; }

        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }

        public string Sort { get; set; }
        public decimal? Min { get; set; }
        public decimal? Max { get; set; }
        public int? BrandId { get; set; }
        public int? TagId { get; set; }
        public int? SizeId { get; set; }
        public int? ColorId { get; set; }
        public int? CategoryId { get; set; }
        public string Q { get; set; }

        public SidebarView Sidebar { get; set; }
    }
}