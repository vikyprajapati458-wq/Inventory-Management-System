using System.Text.Json;
using InventoryManagementSystem.Models;

namespace InventoryManagementSystem.Services;

public class InventoryService
{
    private readonly List<Product> _products = new();
    private readonly string _dataFile = Path.Combine(AppContext.BaseDirectory, "inventory.json");
    private int _nextId = 1;

    public void Load()
    {
        if (!File.Exists(_dataFile)) return;
        try
        {
            var json = File.ReadAllText(_dataFile);
            var loaded = JsonSerializer.Deserialize<List<Product>>(json);
            if (loaded is not null)
            {
                _products.Clear();
                _products.AddRange(loaded);
                _nextId = _products.Count == 0 ? 1 : _products.Max(p => p.Id) + 1;
            }
        }
        catch (JsonException)
        {
            Console.WriteLine("Saved data could not be read. Starting with an empty inventory.");
        }
    }

    public void Save()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(_dataFile, JsonSerializer.Serialize(_products, options));
    }

    public void Add(Product product)
    {
        Validate(product.Name, product.Category, product.Price, product.Quantity, product.LowStockThreshold);
        product.Id = _nextId++;
        _products.Add(product);
        Save();
    }

    public IReadOnlyList<Product> GetAll() =>
        _products.OrderBy(p => p.Name).ToList();

    public IReadOnlyList<Product> Search(string term) =>
        _products.Where(p =>
            p.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
            p.Category.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();

    public IReadOnlyList<Product> GetLowStock() =>
        _products.Where(p => p.IsLowStock).OrderBy(p => p.Quantity).ToList();

    public Product? FindById(int id) => _products.FirstOrDefault(p => p.Id == id);

    public bool Update(int id, string name, string category, decimal price, int threshold)
    {
        var product = FindById(id);
        if (product is null) return false;
        Validate(name, category, price, product.Quantity, threshold);
        product.Name = name.Trim();
        product.Category = category.Trim();
        product.Price = price;
        product.LowStockThreshold = threshold;
        Save();
        return true;
    }

    public bool Delete(int id)
    {
        var product = FindById(id);
        if (product is null) return false;
        _products.Remove(product);
        Save();
        return true;
    }

    public bool StockIn(int id, int quantity)
    {
        var product = FindById(id);
        if (product is null || quantity <= 0) return false;
        product.Quantity += quantity;
        Save();
        return true;
    }

    public bool StockOut(int id, int quantity)
    {
        var product = FindById(id);
        if (product is null || quantity <= 0 || product.Quantity < quantity) return false;
        product.Quantity -= quantity;
        Save();
        return true;
    }

    private static void Validate(string name, string category, decimal price, int quantity, int threshold)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Product name is required.");
        if (string.IsNullOrWhiteSpace(category)) throw new ArgumentException("Category is required.");
        if (price < 0 || quantity < 0 || threshold < 0)
            throw new ArgumentException("Price, quantity and threshold cannot be negative.");
    }
}
