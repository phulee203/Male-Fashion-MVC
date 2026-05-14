using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using malefashion.Models;

namespace malefashion.Controllers.Admin
{
    public class RevenueController : AdminBaseController
    {
        private malefashionEntities db = new malefashionEntities();

        // GET: Admin/Revenue
        public ActionResult Index(string start_date, string end_date)
        {
            DateTime sDate = string.IsNullOrEmpty(start_date) // Nếu không có ngày bắt đầu
                ? DateTime.Now.Date.AddDays(-30) // Mặc định lấy 30 ngày gần nhất
                : DateTime.Parse(start_date).Date; // Ngược lại lấy ngày bắt đầu từ tham số

            DateTime eDate = string.IsNullOrEmpty(end_date) // Nếu không có ngày kết thúc
                ? DateTime.Now.Date.AddDays(1) // Mặc định lấy đến ngày hiện tại + 1 để bao gồm cả ngày hôm nay
                : DateTime.Parse(end_date).Date.AddDays(1); // Ngược lại lấy ngày kết thúc từ tham số + 1 để bao gồm cả ngày hôm nay

            // Lấy đơn hàng trong sDate ~ eDate + 1
            var orders = db.ORDERS
                .Where(o => o.ORDER_DATE >= sDate && o.ORDER_DATE < eDate)
                .ToList();

            var paidStatuses = new[] { "Processing", "Shipped", "Completed" };
            // Lấy danh sách đơn hàng có trạng thái "Processing", "Shipped", "Completed"
            var revenueOrders = orders
                .Where(o => paidStatuses.Contains(o.STATUS))
                .ToList();

            // Lấy doanh thu từng đơn hàng
            var orderRevenues = revenueOrders
                .Select(o =>
                {
                    var items = o.ORDER_ITEMS; // Lấy chi tiết đơn hàng
                    decimal subtotal = items.Sum(i => (i.UNIT_PRICE ?? 0m) * (i.QUANTITY ?? 0)); // Tính tổng tiền hàng của chi tiết
                    decimal discount = o.DISCOUNT_AMOUNT ?? 0m; // Lấy giảm giá của đơn hàng
                    if (discount > subtotal) discount = subtotal; // Giảm giá vượt tổng tiền --> giảm 100%
                    return new
                    {
                        Order = o,
                        Revenue = subtotal - discount
                    };
                })
                .ToList();

            decimal totalRevenue = orderRevenues.Sum(x => x.Revenue); // Tính tổng doanh thu của danh sách đơn hàng
            int totalOrders = orders.Count; // Đém số đơn hàng
            int revenueOrderCount = orderRevenues.Count(x => x.Revenue > 0); // Đếm số đơn hàng có doanh thu > 0

            int cancelled = orders.Count(o => o.STATUS == "Cancelled"); // Đếm số đơn hàng bị hủy
            double cancellationRate = totalOrders > 0 // Nếu số đơn > 0
                ? Math.Round(cancelled * 100.0 / totalOrders, 1) // Tính tỉ lệ hủy đơn
                : 0;

            decimal avgOrderValue = revenueOrderCount > 0 // Nếu số đơn có doanh thu > 0
                ? Math.Round(totalRevenue / revenueOrderCount, 0) // Tính giá trị trung bình đơn hàng
                : 0;

            // Lấy danh sách doanh thu từng ngày
            var daily = orderRevenues
                .Where(x => x.Order.ORDER_DATE.HasValue) // Lọc những đơn có ngày đặt hàng
                .GroupBy(x => x.Order.ORDER_DATE.Value.Date) // Nhóm theo ngày
                .OrderBy(g => g.Key) // Sắp xếp theo ngày
                .ToList();

            var chartLabels = new List<string>();
            var chartData = new List<decimal>();

            foreach (var g in daily)
            {
                chartLabels.Add(g.Key.ToString("dd/MM")); // Nhãn là ngày/tháng
                chartData.Add(g.Sum(x => x.Revenue)); // Dữ liệu là tổng doanh thu trong ngày
            }

            // Top danh mục theo doanh thu
            var paidOrderIds = revenueOrders.Select(o => o.ORDER_ID).ToList();

            var orderItems = db.ORDER_ITEMS
                .Where(oi => paidOrderIds.Contains(oi.ORDER_ID))
                .ToList();

            var catRevenueDict = new Dictionary<string, decimal>();

            foreach (var oi in orderItems)
            {
                var variant = oi.PRODUCT_VARIANTS;
                var product = variant?.PRODUCTS;
                var category = product?.CATEGORIES;
                string catName = category?.CATEGORY_NAME ?? "Other";

                decimal lineTotal = (oi.UNIT_PRICE ?? 0m) * (oi.QUANTITY ?? 0);

                if (catRevenueDict.ContainsKey(catName))
                    catRevenueDict[catName] += lineTotal;
                else
                    catRevenueDict[catName] = lineTotal;
            }

            var topCategories = catRevenueDict
                .OrderByDescending(x => x.Value)
                .Take(5)
                .Select(x => new CategoryRevenue
                {
                    Name = x.Key,
                    Revenue = x.Value
                })
                .ToList();

            var model = new RevenueViewModel
            {
                TotalRevenue = totalRevenue,
                TotalOrders = totalOrders,
                AvgOrderValue = avgOrderValue,
                CancellationRate = cancellationRate,
                StartDate = sDate.ToString("yyyy-MM-dd"),
                EndDate = eDate.ToString("yyyy-MM-dd"),
                ChartLabels = chartLabels,
                ChartData = chartData,
                TopCategories = topCategories
            };

            return View(model);
        }
    }
}