using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace test2_3
{
    public enum OrderStatus
    {
        Processing = 1,
        Shipped = 2,
        Delivered = 3
    }
    public class Order
    {
        public string? orderId { get; set; }
        public string? customerName { get; set; }
        public string status { get; set; }
        public List<OrderItem>? items { get; set; }
        public int totalAmount { get; set; }
    }
}
