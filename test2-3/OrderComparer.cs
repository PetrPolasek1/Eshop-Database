using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace test2_3
{
    public class OrderComparer : IComparer<Order>
    {
        private int GetStatusValue(string status)
        {
            return status switch
            {
                "Processing" => 1,
                "Shipped" => 2,
                "Delivered" => 3,
                _ => int.MaxValue
            };
        }
        public int Compare(Order? x, Order? y)
        {
            int statusX = GetStatusValue(x.status).CompareTo(GetStatusValue(y.status));
            if (statusX != 0)
            {
                return statusX;
            }

            return x.totalAmount.CompareTo(y.totalAmount);
        }

    }
}
