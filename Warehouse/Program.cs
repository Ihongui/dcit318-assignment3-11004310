using System;

class Program
{
    static void Main()
    {
        Warehouse warehouse = new Warehouse();


        warehouse.AddProduct(new Product(1, "Air Conditioner Sigma 1.5Hp R410", 10, 4100m));
        warehouse.AddProduct(new Product(2, "Iron Rod", 3, 120.00m));
        warehouse.AddProduct(new Product(3, "Airpods", 8, 45.00m));
        warehouse.AddProduct(new Product(4, "Sand Bag", 2, 10.00m));

        while (true)
        {
            Console.WriteLine("\n==== Warehouse Inventory Menu ====");
            Console.WriteLine("11. List all products");
            Console.WriteLine("12. View low stock products");
            Console.WriteLine("13. Check total inventory value");
            Console.WriteLine("14. Search product by name");
            Console.WriteLine("0. Exit");
            Console.Write("Please select an option : ");

            string choice = Console.ReadLine()!;
            Console.WriteLine();

            switch (choice)
            {
                case "11":
                    warehouse.ListAllProducts();
                    break;
                case "12":
                    warehouse.ListLowStock();
                    break;
                case "13":
                    Console.WriteLine($"Total Inventory Value: GHS{warehouse.GetTotalInventoryValue()}");
                    break;
                case "14":
                    Console.Write("Enter product name to search: ");
                    string name = Console.ReadLine()!;
                    warehouse.SearchProductByName(name);
                    break;
                case "0":
                    Console.WriteLine("Exiting application.");
                    return;
                default:
                    Console.WriteLine("Invalid choice. Please select between 1 and 5.");
                    break;
            }
        }
    }
}
