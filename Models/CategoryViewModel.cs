using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace malefashion.Models
{
    public class CategoryViewModel
    {
        public CATEGORIES Category { get; set; }
        public List<CATEGORIES> ParentCategories { get; set; }
        public List<CATEGORIES> ChildCategories { get; set; }
        public List<CATEGORIES> CategoryList { get; set; }
    }
}