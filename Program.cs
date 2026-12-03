using InventoryManagementSystem.Models;
using InventoryManagementSystem.Services;

var inventory = new InventoryService();
inventory.Load();

while (true)
{
    Console.Clear();
    Console.WriteLine("======================================");
    Console.WriteLine("       INVENTORY MANAGEMENT SYSTEM");
    Console.WriteLine("======================================");
    Console.WriteLine("1. Add product");
    Console.WriteLine("2. View all products");
    Console.WriteLine("3. Search product");
    Console.WriteLine("4. Update product");
    Console.WriteLine("5. Delete product");
    Console.WriteLine("6. Stock in");
    Console.WriteLine("7. Stock out");
    Console.WriteLine("8. Low-stock report");
    Console.WriteLine("9. Inventory summary");
    Console.WriteLine("0. Exit");
    Console.Write("\nChoose an option: ");

    switch (Console.ReadLine())
    {
        case "1": AddProduct(); break;
        case "2": ShowProducts(inventory.GetAll()); Pause(); break;
        case "3": SearchProduct(); break;
        case "4": UpdateProduct(); break;
        case "5": DeleteProduct(); break;
        case "6": ChangeStock(true); break;
        case "7": ChangeStock(false); break;
        case "8": ShowProducts(inventory.GetLowStock()); Pause(); break;
        case "9": ShowSummary(); Pause(); break;
        case "0":
            inventory.Save();
            Console.WriteLine("Data saved. Goodbye!");
            return;
        default:
            Console.WriteLine("Invalid option.");
            Pause();
            break;
    }
}

void AddProduct()
{
    Console.Write("Product name: ");
    string name = Console.ReadLine() ?? "";
    Console.Write("Category: ");
    string category = Console.ReadLine() ?? "";
    decimal price = ReadDecimal("Price: ");
    int quantity = ReadInt("Opening quantity: ");
    int threshold = ReadInt("Low-stock threshold: ");

    try
    {
        inventory.Add(new Product
        {
            Name = name,
            Category = category,
            Price = price,
            Quantity = quantity,
            LowStockThreshold = threshold
        });
        Console.WriteLine("Product added successfully.");
    }
    catch (ArgumentException ex) { Console.WriteLine(ex.Message); }
    Pause();
}

void SearchProduct()
{
    Console.Write("Enter product name or category: ");
    var term = Console.ReadLine() ?? "";
    ShowProducts(inventory.Search(term));
    Pause();
}

void UpdateProduct()
{
    int id = ReadInt("Product ID to update: ");
    var product = inventory.FindById(id);
    if (product is null) { Console.WriteLine("Product not found."); Pause(); return; }

    Console.Write($"Name ({product.Name}): ");
    string name = Console.ReadLine()!;
    Console.Write($"Category ({product.Category}): ");
    string category = Console.ReadLine()!;
    Console.Write($"Price ({product.Price}): ");
    string priceText = Console.ReadLine()!;
    Console.Write($"Low-stock threshold ({product.LowStockThreshold}): ");
    string thresholdText = Console.ReadLine()!;

    try
    {
        inventory.Update(id,
            string.IsNullOrWhiteSpace(name) ? product.Name : name,
            string.IsNullOrWhiteSpace(category) ? product.Category : category,
            string.IsNullOrWhiteSpace(priceText) ? product.Price : decimal.Parse(priceText),
            string.IsNullOrWhiteSpace(thresholdText) ? product.LowStockThreshold : int.Parse(thresholdText));
        Console.WriteLine("Product updated.");
    }
    catch (Exception ex) { Console.WriteLine($"Could not update: {ex.Message}"); }
    Pause();
}

void DeleteProduct()
{
    int id = ReadInt("Product ID to delete: ");
    Console.Write("Are you sure? (y/n): ");
    if ((Console.ReadLine() ?? "").Trim().ToLower() == "y")
        Console.WriteLine(inventory.Delete(id) ? "Product deleted." : "Product not found.");
    Pause();
}

void ChangeStock(bool stockIn)
{
    int id = ReadInt("Product ID: ");
    int quantity = ReadInt("Quantity: ");
    bool success = stockIn ? inventory.StockIn(id, quantity) : inventory.StockOut(id, quantity);
    Console.WriteLine(success
        ? (stockIn ? "Stock added successfully." : "Stock removed successfully.")
        : "Operation failed. Check product ID and available quantity.");
    Pause();
}

void ShowSummary()
{
    var all = inventory.GetAll();
    Console.WriteLine($"Total products: {all.Count}");
    Console.WriteLine($"Total units in stock: {all.Sum(p => p.Quantity)}");
    Console.WriteLine($"Total stock value: {all.Sum(p => p.Price * p.Quantity):C}");
    Console.WriteLine($"Products below threshold: {inventory.GetLowStock().Count}");
}

void ShowProducts(IReadOnlyList<Product> products)
{
    if (products.Count == 0) { Console.WriteLine("\nNo products found."); return; }
    Console.WriteLine("\nID | Name | Category | Price | Quantity | Alert");
    Console.WriteLine(new string('-', 78));
    foreach (var p in products)
        Console.WriteLine($"{p.Id} | {p.Name} | {p.Category} | {p.Price:C} | {p.Quantity} | {(p.IsLowStock ? "LOW STOCK" : "OK")}");
}

int ReadInt(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (int.TryParse(Console.ReadLine(), out int value) && value >= 0) return value;
        Console.WriteLine("Enter a valid non-negative whole number.");
    }
}

decimal ReadDecimal(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        if (decimal.TryParse(Console.ReadLine(), out decimal value) && value >= 0) return value;
        Console.WriteLine("Enter a valid non-negative amount.");
    }
}

void Pause()
{
    Console.WriteLine("\nPress Enter to continue...");
    Console.ReadLine();
}
