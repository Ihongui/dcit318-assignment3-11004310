using System;
using System.Collections.Generic;
using System.Linq;

public class Warehouse
{
    private List<Product> products = new();

    public void AddProduct(Product product)
    {
        products.Add(product);
    }

    public void ListAllProducts()
    {
        Console.WriteLine("=== All Products in Inventory ===");
        foreach (var product in products)
        {
            Console.WriteLine(product);
        }
    }

    public void ListLowStock(int threshold = 5)
    {
        var lowStock = products.Where(p => p.Quantity <= threshold);

        Console.WriteLine($"\n=== Low Stock Products (≤ {threshold}) ===");
        foreach (var product in lowStock)
        {
            Console.WriteLine(product);
        }

        if (!lowStock.Any())
        {
            Console.WriteLine("No low stock products found.");
        }
    }

    public decimal GetTotalInventoryValue()
    {
        return products.Sum(p => p.Price * p.Quantity);
    }

    public void SearchProductByName(string name)
    {
        var matches = products
            .Where(p => p.Name.ToLower().Contains(name.ToLower()));

        Console.WriteLine($"\n=== Search Results for \"{name}\" ===");
        foreach (var match in matches)
        {
            Console.WriteLine(match);
        }

        if (!matches.Any())
        {
            Console.WriteLine("No matching products found.");
        }
    }
}
