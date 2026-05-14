using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace malefashion.Models
{
    public class SidebarView
    {
        public IEnumerable<BRANDS> Brands { get; set; }
        public IEnumerable<TAGS> Tags { get; set; }
        public IEnumerable<SIZES> Sizes { get; set; }
        public IEnumerable<COLORS> Colors { get; set; }
        public IEnumerable<CATEGORIES> Categories { get; set; }
        public IEnumerable<Tuple<string, decimal?, decimal?>> PriceRanges { get; set; }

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
    }
}