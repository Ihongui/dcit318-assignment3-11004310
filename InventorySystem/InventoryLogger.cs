using System.Text.Json;

public class InventoryLogger<T> where T : IInventoryEntity
{
    private List<T> _log = new();
    private string _filePath;

    public InventoryLogger(string filePath)
    {
        _filePath = filePath;
    }

    public void Add(T item)
    {
        _log.Add(item);
    }

    public List<T> GetAll()
    {
        return _log;
    }

    public void SaveToFile()
    {
        try
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            string json = JsonSerializer.Serialize(_log, options);
            File.WriteAllText(_filePath, json);
            Console.WriteLine(" Data saved successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error saving data: {ex.Message}");
        }
    }

    public void LoadFromFile()
    {
        try
        {
            if (File.Exists(_filePath))
            {
                string json = File.ReadAllText(_filePath);
                _log = JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
                Console.WriteLine(" Data loaded successfully.");
            }
            else
            {
                Console.WriteLine(" File not found. Starting with empty log.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($" Error loading data: {ex.Message}");
        }
    }
}
