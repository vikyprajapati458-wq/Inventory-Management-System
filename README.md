# Inventory Management System (C#)

A beginner-friendly C# console application for managing products and stock.

## Features
- Add, view, search, update and delete products
- Stock-in and stock-out operations
- Prevents stock-out when requested quantity is unavailable
- Low-stock report using a configurable threshold
- Inventory summary and total stock value
- Saves data automatically in a local `inventory.json` file

## Technology
- C#
- .NET 8
- JSON file storage
- Object-oriented programming

## Requirements
Install the .NET 8 SDK.

## Run the project
Open a terminal in this folder and run:

```bash
dotnet restore
dotnet run
```

## Example workflow
1. Select `1` to add a product.
2. Enter its name, category, price, opening quantity and low-stock threshold.
3. Select `2` to view all products.
4. Use `6` to add stock or `7` to remove stock.
5. Select `8` to view low-stock items.
6. Select `9` to see the inventory summary.
7. Select `0` to exit. Data is saved automatically after each change.

## Project structure
```text
InventoryManagementSystem/
├── Models/
│   └── Product.cs
├── Services/
│   └── InventoryService.cs
├── Program.cs
├── InventoryManagementSystem.csproj
└── README.md
```

## GitHub upload
1. Create or sign in to your GitHub account.
2. Create a new **public** repository named `InventoryManagementSystem`.
3. Upload the contents of this project folder (not just the ZIP file).
4. Add the README.md file and commit the changes.
5. Copy the repository URL, for example:
   `https://github.com/YOUR-USERNAME/InventoryManagementSystem`
6. Paste that URL into the internship form's GitHub project URL field.

Replace `YOUR-USERNAME` with your actual GitHub username. Do not submit the example URL.

## Notes
This is a local learning project. It does not include cloud hosting, multi-user login, or a production database.
