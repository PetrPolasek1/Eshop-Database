using System.Globalization;

namespace test2_3
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            // Nastavení CultureInfo pro konzistentní formátování
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

            Eshop eshop = new Eshop();

            try
            {
                eshop.Load("data.json");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Chyba při načítání dat: " + ex.Message);
                return;
            }

            Console.WriteLine("Počty objednaných kusů jednotlivých produktů:");
            Console.WriteLine("--------------------------------------------");
            // výpis statistik
            eshop.PrintStats();

            Console.WriteLine();

            // seřazení objednávek
            eshop.Sort(new OrderComparer());

            Console.WriteLine("--------------------------------------------");
            Console.WriteLine("Zákazníci a počty produktů v jejich objednávkách:");
            Console.WriteLine("--------------------------------------------");
            // enumerování zákazníků a jimi zakoupených produktů
            foreach (OrderItemCustomer item in eshop.GetOrderItemsCustomers())
            {
                Console.WriteLine(item.CustomerName + ": " + item.ProductName + " - " + item.Quantity);
            }
        }
    }
}
