public class Product
{
    public int Id { get; }
    public string Name { get; }
    public int Quantity { get; set; }
    public decimal Price { get; }

    public Product(int id, string name, int quantity, decimal price)
    {
        Id = id;
        Name = name;
        Quantity = quantity;
        Price = price;
    }

    public override string ToString()
    {
        return $"[ID: {Id}] {Name} - Qty: {Quantity}, Unit Price: GHS{Price}";
    }
}
