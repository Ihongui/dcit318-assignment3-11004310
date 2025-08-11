public class InventoryApp
{
    private InventoryLogger<InventoryItem> _logger;

    public InventoryApp(string filePath)
    {
        _logger = new InventoryLogger<InventoryItem>(filePath);
    }

    public void SeedSampleData()
    {
        _logger.Add(new InventoryItem(1, "Laptop", 5, DateTime.Now));
        _logger.Add(new InventoryItem(2, "Mouse", 20, DateTime.Now));
        _logger.Add(new InventoryItem(3, "Keyboard", 15, DateTime.Now));
        _logger.Add(new InventoryItem(4, "Monitor", 7, DateTime.Now));
        _logger.Add(new InventoryItem(5, "Printer", 3, DateTime.Now));
        _logger.Add(new InventoryItem(6, "Mouse Pad", 10, DateTime.Now));
        _logger.Add(new InventoryItem(7, "USB Cable", 25, DateTime.Now));
        _logger.Add(new InventoryItem(8, "HDMI Cable", 12, DateTime.Now));
        Console.WriteLine(" Thank you for using the Inventory System. Sample data seeded successfully.");
    }

    public void SaveData()
    {
        _logger.SaveToFile();
    }

    public void LoadData()
    {
        _logger.LoadFromFile();
    }

    public void PrintAllItems()
    {
        var items = _logger.GetAll();
        Console.WriteLine("\n--- Inventory Items ---");
        foreach (var item in items)
        {
            Console.WriteLine($"ID: {item.Id}, Name: {item.Name}, Qty: {item.Quantity}, Date Added: {item.DateAdded}");
        }
        Console.WriteLine("--- Thank you for using the Inventory System ---\n");
    }
}
