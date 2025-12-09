using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace test2_3
{
    public class OrderItemCustomer
    {
        public string CustomerName { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public OrderItemCustomer(string customerName, string productName, int quantity)
        {
            CustomerName = customerName;
            ProductName = productName;
            Quantity = quantity;
        }
    }
}
