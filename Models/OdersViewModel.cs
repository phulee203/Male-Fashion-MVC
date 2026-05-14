using System.Collections.Generic;

namespace malefashion.Models
{
    public class OrdersViewModel
    {
        // Dùng cho trang Index
        public List<ORDERS> Orders { get; set; }
        public string Search { get; set; }

        // Dùng cho trang Show / Edit
        public ORDERS Order { get; set; }
        public List<ORDER_ITEMS> OrderItems { get; set; }
    }
}