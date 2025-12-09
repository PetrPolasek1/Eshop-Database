using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test2_3
{
    public class OrderItem
    {
        public string? productId { get; set; }
        public string? productName { get; set; }
        public string? category { get; set; }
        public int quantity { get; set; }
        public int pricePerUnit { get; set; }
    }
}
