using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace test2_3
{
    public class Eshop
    {
        private List<Order> orders = new List<Order>();

        public void Add(Order order)
        {
            orders.Add(order);
        }

        public void Load(string filePath)
        {
           
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Soubor s daty nebyl nalezen: {filePath}");
            }

            string jsonString = File.ReadAllText(filePath);
            var data = JsonSerializer.Deserialize<List<Order>>(jsonString);

            if (data == null)
            {
                throw new Exception("Invalid JSON data. Deserializace vrátila null.");
            }
            foreach (var order in data)
            {
                if (order != null && order.items != null)
                {
                    this.Add(order);
                }
            }
        }

        public void PrintStats()
        {
            var productSales = orders
                .SelectMany(o => o.items)
                .GroupBy(i => i.productId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    TotalQuantity = g.Sum(i => i.quantity)
                })
                .OrderBy(ps => ps.ProductId);

            foreach (var ps in productSales)
            {
                Console.WriteLine($"{ps.ProductId}: {ps.TotalQuantity}");
            }
        }

        public void Sort(IComparer<Order> comparer)
        {
            orders.Sort(comparer);
        }

        public IEnumerable<OrderItemCustomer> GetOrderItemsCustomers()
        {
            foreach (var order in orders)
            {
                foreach(var item in order.items)
                {
                    yield return new OrderItemCustomer(order.customerName, item.productName, item.quantity);
                }
            }
        }
    }
}
