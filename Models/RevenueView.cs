using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace malefashion.Models
{
    public class RevenueViewModel
    {
        public decimal TotalRevenue { get; set; }
        public int TotalOrders { get; set; }
        public decimal AvgOrderValue { get; set; }
        public double CancellationRate { get; set; }

        public List<string> ChartLabels { get; set; }
        public List<decimal> ChartData { get; set; }
        public List<CategoryRevenue> TopCategories { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
    }

    public class CategoryRevenue
    {
        public string Name { get; set; }
        public decimal Revenue { get; set; }
    }
}