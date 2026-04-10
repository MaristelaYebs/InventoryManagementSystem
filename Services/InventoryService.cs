using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Utilities;

namespace InventoryManagementSystem.Services
{
    public class InventoryService
    {
        private readonly List<Category> _categories = new List<Category>();
        private readonly List<Supplier> _suppliers = new List<Supplier>();
        private readonly List<Product> _products = new List<Product>();
        private readonly List<User> _users = new List<User>();
        private readonly List<TransactionRecord> _transactions = new List<TransactionRecord>();

        private int _categoryCounter = 1;
        private int _supplierCounter = 1;
        private int _productCounter = 1;
        private int _userCounter = 1;
        private int _transactionCounter = 1;

        private readonly User _currentUser;

        public InventoryService(User currentUser)
        {
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            _users.Add(_currentUser);
            SeedDefaultInventory();
        }

        /// <summary>
        /// Preloads five categories, five suppliers, and five products with varied prices and stock.
        /// </summary>
        private void SeedDefaultInventory()
        {
            var catElectronics = new Category(_categoryCounter++, "Electronics");
            var catOffice = new Category(_categoryCounter++, "Office Supplies");
            var catFurniture = new Category(_categoryCounter++, "Furniture");
            var catFood = new Category(_categoryCounter++, "Food & Beverage");
            var catTools = new Category(_categoryCounter++, "Tools");
            _categories.AddRange(new[]
            {
                catElectronics, catOffice, catFurniture, catFood, catTools
            });

            var supTech = new Supplier(_supplierCounter++, "TechDistro Inc.", "555-0101");
            var supPaper = new Supplier(_supplierCounter++, "PaperPlus Co.", "555-0102");
            var supWood = new Supplier(_supplierCounter++, "WoodWorks Ltd.", "555-0103");
            var supFresh = new Supplier(_supplierCounter++, "FreshMart Supply", "555-0104");
            var supTools = new Supplier(_supplierCounter++, "ProTool Depot", "555-0105");
            _suppliers.AddRange(new[]
            {
                supTech, supPaper, supWood, supFresh, supTools
            });

            var seedItems = new[]
            {
                new { Name = "Wireless Mouse", Category = catElectronics, Supplier = supTech, Price = 24.99m, Stock = 45 },
                new { Name = "Notebook Set", Category = catOffice, Supplier = supPaper, Price = 12.50m, Stock = 120 },
                new { Name = "LED Desk Lamp", Category = catFurniture, Supplier = supWood, Price = 39.00m, Stock = 18 },
                new { Name = "Coffee Beans 1kg", Category = catFood, Supplier = supFresh, Price = 18.75m, Stock = 60 },
                new { Name = "Screwdriver Kit", Category = catTools, Supplier = supTools, Price = 15.00m, Stock = 35 }
            };

            foreach (var item in seedItems)
            {
                var product = new Product(_productCounter++, item.Name, item.Category, item.Supplier, item.Price, item.Stock);
                _products.Add(product);

                if (item.Stock > 0)
                {
                    _transactions.Add(new TransactionRecord(
                        _transactionCounter++,
                        product,
                        "Initial Stock",
                        item.Stock,
                        _currentUser.FullName));
                }
            }
        }

        public void AddCategory()
        {
            Console.Clear();
            PrintHeading("ADD CATEGORY");

            try
            {
                string name = InputHelper.GetValidatedString("Enter category name: ");

                if (CategoryExistsByName(name))
                {
                    Console.WriteLine("That category name is already in use.");
                    return;
                }

                var category = new Category(_categoryCounter++, name);
                _categories.Add(category);

                Console.WriteLine("Category added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not add category: " + ex.Message);
            }
        }

        public void AddSupplier()
        {
            Console.Clear();
            PrintHeading("ADD SUPPLIER");

            try
            {
                string name = InputHelper.GetValidatedString("Enter supplier name: ");
                string contact = InputHelper.GetValidatedString("Enter contact number: ", minLength: 3);

                if (SupplierExistsByName(name))
                {
                    Console.WriteLine("That supplier name is already in use.");
                    return;
                }

                var supplier = new Supplier(_supplierCounter++, name, contact);
                _suppliers.Add(supplier);

                Console.WriteLine("Supplier added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not add supplier: " + ex.Message);
            }
        }

        public void AddProduct()
        {
            Console.Clear();
            PrintHeading("ADD PRODUCT");

            try
            {
                if (!_categories.Any())
                {
                    Console.WriteLine("Add at least one category before adding a product.");
                    return;
                }

                if (!_suppliers.Any())
                {
                    Console.WriteLine("Add at least one supplier before adding a product.");
                    return;
                }

                string name = InputHelper.GetValidatedString("Enter product name: ");

                if (ProductExistsByName(name))
                {
                    Console.WriteLine("A product with that name already exists.");
                    return;
                }

                Category selectedCategory = PromptForExistingCategory("Select category");
                Supplier selectedSupplier = PromptForExistingSupplier("Select supplier");

                decimal price = InputHelper.GetValidDecimal("Enter price: ", 0m);
                int stock = InputHelper.GetValidInt("Enter initial stock quantity: ", 0);

                var product = new Product(_productCounter++, name, selectedCategory, selectedSupplier, price, stock);
                _products.Add(product);

                if (stock > 0)
                {
                    var transaction = new TransactionRecord(
                        _transactionCounter++,
                        product,
                        "Initial Stock",
                        stock,
                        _currentUser.FullName
                    );
                    _transactions.Add(transaction);
                }

                Console.WriteLine("Product added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not add product: " + ex.Message);
            }
        }

        public void ViewProducts()
        {
            Console.Clear();
            PrintHeading("ALL PRODUCTS");

            try
            {
                if (!_products.Any())
                {
                    Console.WriteLine("No products found.");
                    return;
                }

                PrintProductTable(_products);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not list products: " + ex.Message);
            }
        }

        public void SearchProducts()
        {
            Console.Clear();
            PrintHeading("SEARCH PRODUCTS");

            try
            {
                if (!_products.Any())
                {
                    Console.WriteLine("No products to search.");
                    return;
                }

                string keyword = InputHelper.GetNonEmptyString("Enter product name (or part of the name): ");

                List<Product> results = _products
                    .Where(p => p.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();

                if (!results.Any())
                {
                    Console.WriteLine("No matching products found.");
                    return;
                }

                Console.WriteLine();
                Console.WriteLine("Search results:");
                PrintProductTable(results);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Search failed: " + ex.Message);
            }
        }

        public void UpdateProduct()
        {
            Console.Clear();
            PrintHeading("UPDATE PRODUCT");

            try
            {
                if (!_products.Any())
                {
                    Console.WriteLine("No products available.");
                    return;
                }

                if (!_categories.Any() || !_suppliers.Any())
                {
                    Console.WriteLine("Categories and suppliers are required. Add them first.");
                    return;
                }

                PrintProductTable(_products);
                Product product = PromptForExistingProduct("Enter the product ID to update: ");

                string newName = InputHelper.GetNonEmptyString("Enter new product name: ");

                if (ProductExistsByName(newName, excludeProductId: product.ProductId))
                {
                    Console.WriteLine("Another product already uses that name.");
                    return;
                }

                Category selectedCategory = PromptForExistingCategory("Select new category");
                Supplier selectedSupplier = PromptForExistingSupplier("Select new supplier");

                decimal newPrice = InputHelper.GetValidDecimal("Enter new price: ", 0m);

                Console.WriteLine();
                Console.WriteLine("Summary of changes:");
                Console.WriteLine("  Name:     " + product.Name + " -> " + newName);
                Console.WriteLine("  Category: " + product.Category.Name + " -> " + selectedCategory.Name);
                Console.WriteLine("  Supplier: " + product.Supplier.Name + " -> " + selectedSupplier.Name);
                Console.WriteLine("  Price:    " + product.Price.ToString("N2", CultureInfo.CurrentCulture) + " -> " + newPrice.ToString("N2", CultureInfo.CurrentCulture));
                Console.WriteLine();

                if (!InputHelper.GetYesNo("Save these changes? (Y/N): "))
                {
                    Console.WriteLine("Update cancelled.");
                    return;
                }

                product.UpdateDetails(newName, selectedCategory, selectedSupplier, newPrice);
                Console.WriteLine("Product updated successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not update product: " + ex.Message);
            }
        }

        public void DeleteProduct()
        {
            Console.Clear();
            PrintHeading("DELETE PRODUCT");

            try
            {
                if (!_products.Any())
                {
                    Console.WriteLine("No products available.");
                    return;
                }

                PrintProductTable(_products);
                Product product = PromptForExistingProduct("Enter the product ID to delete: ");

                Console.WriteLine();
                Console.WriteLine("You are about to delete: " + product.Name + " (ID " + product.ProductId + ").");

                if (!InputHelper.GetYesNo("Delete this product? (Y/N): "))
                {
                    Console.WriteLine("Delete cancelled.");
                    return;
                }

                _products.Remove(product);
                Console.WriteLine("Product deleted successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not delete product: " + ex.Message);
            }
        }

        public void RestockProduct()
        {
            Console.Clear();
            PrintHeading("RESTOCK PRODUCT");

            try
            {
                if (!_products.Any())
                {
                    Console.WriteLine("No products available.");
                    return;
                }

                PrintProductTable(_products);
                Product product = PromptForExistingProduct("Enter the product ID to restock: ");

                int quantity = InputHelper.GetValidInt("Enter quantity to add: ", 1);

                if (product.StockQuantity > int.MaxValue - quantity)
                {
                    Console.WriteLine("That quantity is too large for the current stock total.");
                    return;
                }

                product.Restock(quantity);

                var transaction = new TransactionRecord(
                    _transactionCounter++,
                    product,
                    "Restock",
                    quantity,
                    _currentUser.FullName
                );
                _transactions.Add(transaction);

                Console.WriteLine("Product restocked successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not restock product: " + ex.Message);
            }
        }

        public void DeductStock()
        {
            Console.Clear();
            PrintHeading("DEDUCT STOCK");

            try
            {
                if (!_products.Any())
                {
                    Console.WriteLine("No products available.");
                    return;
                }

                PrintProductTable(_products);
                Product product = PromptForExistingProduct("Enter the product ID to deduct stock from: ");

                if (product.StockQuantity <= 0)
                {
                    Console.WriteLine("This product is out of stock. Nothing to deduct.");
                    return;
                }

                int quantity = InputHelper.GetValidInt(
                    "Enter quantity to deduct (1-" + product.StockQuantity + "): ",
                    1,
                    product.StockQuantity);

                product.DeductStock(quantity);

                var transaction = new TransactionRecord(
                    _transactionCounter++,
                    product,
                    "Deduct",
                    quantity,
                    _currentUser.FullName
                );
                _transactions.Add(transaction);

                Console.WriteLine("Stock deducted successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not deduct stock: " + ex.Message);
            }
        }

        public void ViewTransactionHistory()
        {
            Console.Clear();
            PrintHeading("TRANSACTION HISTORY");

            try
            {
                if (!_transactions.Any())
                {
                    Console.WriteLine("No transactions found.");
                    return;
                }

                PrintTransactionTable(_transactions);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not show transactions: " + ex.Message);
            }
        }

        public void ShowLowStockItems()
        {
            Console.Clear();
            PrintHeading("LOW-STOCK ITEMS");

            try
            {
                if (!_products.Any())
                {
                    Console.WriteLine("No products in inventory.");
                    return;
                }

                int threshold = InputHelper.GetValidInt("Enter low-stock threshold (0 or higher): ", 0);

                List<Product> lowStockProducts = _products
                    .Where(p => p.StockQuantity <= threshold)
                    .ToList();

                if (!lowStockProducts.Any())
                {
                    Console.WriteLine("No products at or below that threshold.");
                    return;
                }

                Console.WriteLine();
                PrintProductTable(lowStockProducts);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not list low-stock items: " + ex.Message);
            }
        }

        public void ComputeTotalInventoryValue()
        {
            Console.Clear();
            PrintHeading("TOTAL INVENTORY VALUE");

            try
            {
                if (!_products.Any())
                {
                    Console.WriteLine("No products in inventory.");
                    return;
                }

                decimal totalValue = _products.Sum(p => p.GetInventoryValue());
                Console.WriteLine();
                Console.WriteLine("Total inventory value: " + totalValue.ToString("N2", CultureInfo.CurrentCulture));
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not compute value: " + ex.Message);
            }
        }

        // --- Helpers: existence & duplicates ---

        private bool CategoryExistsByName(string name)
        {
            return _categories.Any(c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        private bool SupplierExistsByName(string name)
        {
            return _suppliers.Any(s => s.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        private bool ProductExistsByName(string name, int? excludeProductId = null)
        {
            return _products.Any(p =>
                (!excludeProductId.HasValue || p.ProductId != excludeProductId.Value) &&
                p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
        }

        private Category PromptForExistingCategory(string title)
        {
            Console.WriteLine();
            Console.WriteLine("--- " + title.ToUpperInvariant() + " ---");
            PrintCategoryList();

            while (true)
            {
                int id = InputHelper.GetValidInt("Enter category ID: ", 1);
                Category found = _categories.FirstOrDefault(c => c.CategoryId == id);
                if (found != null)
                    return found;

                Console.WriteLine("No category with that ID. Pick an ID from the list.");
            }
        }

        private Supplier PromptForExistingSupplier(string title)
        {
            Console.WriteLine();
            Console.WriteLine("--- " + title.ToUpperInvariant() + " ---");
            PrintSupplierList();

            while (true)
            {
                int id = InputHelper.GetValidInt("Enter supplier ID: ", 1);
                Supplier found = _suppliers.FirstOrDefault(s => s.SupplierId == id);
                if (found != null)
                    return found;

                Console.WriteLine("No supplier with that ID. Pick an ID from the list.");
            }
        }

        private Product PromptForExistingProduct(string prompt)
        {
            while (true)
            {
                int id = InputHelper.GetValidInt(prompt, 1);
                Product found = _products.FirstOrDefault(p => p.ProductId == id);
                if (found != null)
                    return found;

                Console.WriteLine("No product with that ID. Try again.");
            }
        }

        // --- Console formatting ---

        private static void PrintHeading(string title)
        {
            Console.WriteLine("-----------------------------------------");
            Console.WriteLine(" " + title);
            Console.WriteLine("-----------------------------------------");
            Console.WriteLine();
        }

        private void PrintCategoryList()
        {
            foreach (Category c in _categories)
                Console.WriteLine("  " + c);
        }

        private void PrintSupplierList()
        {
            foreach (Supplier s in _suppliers)
                Console.WriteLine("  " + s);
        }

        private static void PrintProductTable(IEnumerable<Product> products)
        {
            const int wId = 4;
            const int wName = 26;
            const int wCat = 16;
            const int wSup = 16;
            const int wPrice = 12;
            const int wStock = 8;

            string line = new string('-', wId + wName + wCat + wSup + wPrice + wStock + 14);
            Console.WriteLine(line);
            Console.WriteLine(
                PadRight("ID", wId) + " | " +
                PadRight("Product", wName) + " | " +
                PadRight("Category", wCat) + " | " +
                PadRight("Supplier", wSup) + " | " +
                PadLeft("Price", wPrice) + " | " +
                PadLeft("Stock", wStock));
            Console.WriteLine(line);

            foreach (Product p in products)
            {
                Console.WriteLine(
                    PadRight(p.ProductId.ToString(CultureInfo.InvariantCulture), wId) + " | " +
                    PadRight(p.Name, wName) + " | " +
                    PadRight(p.Category.Name, wCat) + " | " +
                    PadRight(p.Supplier.Name, wSup) + " | " +
                    PadLeft(p.Price.ToString("N2", CultureInfo.CurrentCulture), wPrice) + " | " +
                    PadLeft(p.StockQuantity.ToString(CultureInfo.InvariantCulture), wStock));
            }

            Console.WriteLine(line);
        }

        private static void PrintTransactionTable(IEnumerable<TransactionRecord> rows)
        {
            const int wId = 4;
            const int wDate = 20;
            const int wType = 12;
            const int wProd = 22;
            const int wQty = 6;
            const int wBy = 18;

            string line = new string('-', wId + wDate + wType + wProd + wQty + wBy + 18);
            Console.WriteLine(line);
            Console.WriteLine(
                PadRight("ID", wId) + " | " +
                PadRight("Date", wDate) + " | " +
                PadRight("Type", wType) + " | " +
                PadRight("Product", wProd) + " | " +
                PadLeft("Qty", wQty) + " | " +
                PadRight("By", wBy));
            Console.WriteLine(line);

            foreach (TransactionRecord t in rows)
            {
                Console.WriteLine(
                    PadRight(t.TransactionId.ToString(CultureInfo.InvariantCulture), wId) + " | " +
                    PadRight(t.Date.ToString("g", CultureInfo.CurrentCulture), wDate) + " | " +
                    PadRight(t.TransactionType, wType) + " | " +
                    PadRight(t.Product.Name, wProd) + " | " +
                    PadLeft(t.Quantity.ToString(CultureInfo.InvariantCulture), wQty) + " | " +
                    PadRight(t.PerformedBy, wBy));
            }

            Console.WriteLine(line);
        }

        private static string PadRight(string text, int width)
        {
            if (string.IsNullOrEmpty(text))
                return new string(' ', width);

            if (text.Length > width)
                return text.Substring(0, width - 1) + ".";

            return text.PadRight(width);
        }

        private static string PadLeft(string text, int width)
        {
            if (string.IsNullOrEmpty(text))
                return new string(' ', width);

            if (text.Length > width)
                return text.Substring(0, width - 1) + ".";

            return text.PadLeft(width);
        }
    }
}
