using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Utilities;

namespace InventoryManagementSystem.Services
{
    // In-memory inventory, users, and transactions (no database).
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

        // Registers the logged-in user and seeds default sample data.
        public InventoryService(User currentUser)
        {
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
            _users.Add(_currentUser);
            SeedDefaultInventory();
        }

        // Loads starter categories, suppliers, products, and matching initial stock transactions.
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
            BeginInteractiveScreen("ADD CATEGORY");

            try
            {
                string name = InputHelper.GetValidatedStringCancelable("Enter category name: ");
                if (name == null)
                {
                    ShowCancelled();
                    return;
                }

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
            BeginInteractiveScreen("ADD SUPPLIER");

            try
            {
                string name = InputHelper.GetValidatedStringCancelable("Enter supplier name: ");
                if (name == null)
                {
                    ShowCancelled();
                    return;
                }

                string contact = InputHelper.GetValidatedStringCancelable("Enter contact number: ", minLength: 3);
                if (contact == null)
                {
                    ShowCancelled();
                    return;
                }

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
            BeginInteractiveScreen("ADD PRODUCT");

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

                string name = InputHelper.GetValidatedStringCancelable("Enter product name: ");
                if (name == null)
                {
                    ShowCancelled();
                    return;
                }

                if (ProductExistsByName(name))
                {
                    Console.WriteLine("A product with that name already exists.");
                    return;
                }

                Category selectedCategory = PromptForExistingCategory("Select category");
                if (selectedCategory == null)
                {
                    ShowCancelled();
                    return;
                }

                Supplier selectedSupplier = PromptForExistingSupplier("Select supplier");
                if (selectedSupplier == null)
                {
                    ShowCancelled();
                    return;
                }

                decimal? price = InputHelper.GetValidDecimalCancelable("Enter price (or cancel): ", 0m);
                if (!price.HasValue)
                {
                    ShowCancelled();
                    return;
                }

                int? stock = InputHelper.GetValidIntCancelable("Enter initial stock quantity (or cancel): ", 0);
                if (!stock.HasValue)
                {
                    ShowCancelled();
                    return;
                }

                var product = new Product(_productCounter++, name, selectedCategory, selectedSupplier, price.Value, stock.Value);
                _products.Add(product);

                if (stock.Value > 0)
                {
                    var transaction = new TransactionRecord(
                        _transactionCounter++,
                        product,
                        "Initial Stock",
                        stock.Value,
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
                    ShowReadOnlyDone();
                    return;
                }

                PrintProductTable(_products);
                ShowReadOnlyDone();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not list products: " + ex.Message);
            }
        }

        public void SearchProducts()
        {
            BeginInteractiveScreen("SEARCH PRODUCTS");

            try
            {
                if (!_products.Any())
                {
                    Console.WriteLine("No products to search.");
                    ShowReadOnlyDone();
                    return;
                }

                string keyword = InputHelper.GetNonEmptyStringCancelable("Enter product name (or part of the name): ");
                if (keyword == null)
                {
                    ShowCancelled();
                    return;
                }

                List<Product> results = _products
                    .Where(p => p.Name.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();

                if (!results.Any())
                {
                    Console.WriteLine("No matching products found.");
                    ShowReadOnlyDone();
                    return;
                }

                Console.WriteLine();
                Console.WriteLine("Search results:");
                PrintProductTable(results);
                ShowReadOnlyDone();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Search failed: " + ex.Message);
            }
        }

        public void UpdateProduct()
        {
            BeginInteractiveScreen("UPDATE PRODUCT");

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
                Product product = PromptForExistingProduct("Enter the product ID to update (0 = cancel): ");
                if (product == null)
                {
                    ShowCancelled();
                    return;
                }

                string newName = InputHelper.GetNonEmptyStringCancelable("Enter new product name: ");
                if (newName == null)
                {
                    ShowCancelled();
                    return;
                }

                if (ProductExistsByName(newName, excludeProductId: product.ProductId))
                {
                    Console.WriteLine("Another product already uses that name.");
                    return;
                }

                Category selectedCategory = PromptForExistingCategory("Select new category");
                if (selectedCategory == null)
                {
                    ShowCancelled();
                    return;
                }

                Supplier selectedSupplier = PromptForExistingSupplier("Select new supplier");
                if (selectedSupplier == null)
                {
                    ShowCancelled();
                    return;
                }

                decimal? newPrice = InputHelper.GetValidDecimalCancelable("Enter new price (or cancel): ", 0m);
                if (!newPrice.HasValue)
                {
                    ShowCancelled();
                    return;
                }

                Console.WriteLine();
                Console.WriteLine("Summary of changes:");
                Console.WriteLine("  Name:     " + product.Name + " -> " + newName);
                Console.WriteLine("  Category: " + product.Category.Name + " -> " + selectedCategory.Name);
                Console.WriteLine("  Supplier: " + product.Supplier.Name + " -> " + selectedSupplier.Name);
                Console.WriteLine("  Price:    " + product.Price.ToString("N2", CultureInfo.CurrentCulture) + " -> " + newPrice.Value.ToString("N2", CultureInfo.CurrentCulture));
                Console.WriteLine();

                bool? confirm = InputHelper.GetYesNoCancelable("Save these changes? (Y/N/cancel): ");
                if (!confirm.HasValue)
                {
                    ShowCancelled();
                    return;
                }

                if (!confirm.Value)
                {
                    Console.WriteLine("Update cancelled.");
                    return;
                }

                product.UpdateDetails(newName, selectedCategory, selectedSupplier, newPrice.Value);
                Console.WriteLine("Product updated successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not update product: " + ex.Message);
            }
        }

        public void DeleteProduct()
        {
            BeginInteractiveScreen("DELETE PRODUCT");

            try
            {
                if (!_products.Any())
                {
                    Console.WriteLine("No products available.");
                    return;
                }

                PrintProductTable(_products);
                Product product = PromptForExistingProduct("Enter the product ID to delete (0 = cancel): ");
                if (product == null)
                {
                    ShowCancelled();
                    return;
                }

                Console.WriteLine();
                Console.WriteLine("You are about to delete: " + product.Name + " (ID " + product.ProductId + ").");

                bool? confirm = InputHelper.GetYesNoCancelable("Delete this product? (Y/N/cancel): ");
                if (!confirm.HasValue)
                {
                    ShowCancelled();
                    return;
                }

                if (!confirm.Value)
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
            BeginInteractiveScreen("RESTOCK PRODUCT");

            try
            {
                if (!_products.Any())
                {
                    Console.WriteLine("No products available.");
                    return;
                }

                PrintProductTable(_products);
                Product product = PromptForExistingProduct("Enter the product ID to restock (0 = cancel): ");
                if (product == null)
                {
                    ShowCancelled();
                    return;
                }

                int? quantity = InputHelper.GetValidIntCancelable("Enter quantity to add (or cancel): ", 1);
                if (!quantity.HasValue)
                {
                    ShowCancelled();
                    return;
                }

                if (product.StockQuantity > int.MaxValue - quantity.Value)
                {
                    Console.WriteLine("That quantity is too large for the current stock total.");
                    return;
                }

                product.Restock(quantity.Value);

                var transaction = new TransactionRecord(
                    _transactionCounter++,
                    product,
                    "Restock",
                    quantity.Value,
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
            BeginInteractiveScreen("DEDUCT STOCK");

            try
            {
                if (!_products.Any())
                {
                    Console.WriteLine("No products available.");
                    return;
                }

                PrintProductTable(_products);
                Product product = PromptForExistingProduct("Enter the product ID to deduct stock from (0 = cancel): ");
                if (product == null)
                {
                    ShowCancelled();
                    return;
                }

                if (product.StockQuantity <= 0)
                {
                    Console.WriteLine("This product is out of stock. Nothing to deduct.");
                    return;
                }

                int? quantity = InputHelper.GetValidIntCancelable(
                    "Enter quantity to deduct (1-" + product.StockQuantity + ", 0 = cancel): ",
                    1,
                    product.StockQuantity);

                if (!quantity.HasValue)
                {
                    ShowCancelled();
                    return;
                }

                product.DeductStock(quantity.Value);

                var transaction = new TransactionRecord(
                    _transactionCounter++,
                    product,
                    "Deduct",
                    quantity.Value,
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
                    ShowReadOnlyDone();
                    return;
                }

                PrintTransactionTable(_transactions);
                ShowReadOnlyDone();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not show transactions: " + ex.Message);
            }
        }

        public void ShowLowStockItems()
        {
            BeginInteractiveScreen("LOW-STOCK ITEMS");

            try
            {
                if (!_products.Any())
                {
                    Console.WriteLine("No products in inventory.");
                    return;
                }

                int? threshold = InputHelper.GetValidIntCancelable("Enter low-stock threshold (0 or higher, or cancel): ", 0);
                if (!threshold.HasValue)
                {
                    ShowCancelled();
                    return;
                }

                List<Product> lowStockProducts = _products
                    .Where(p => p.StockQuantity <= threshold.Value)
                    .ToList();

                if (!lowStockProducts.Any())
                {
                    Console.WriteLine("No products at or below that threshold.");
                    ShowReadOnlyDone();
                    return;
                }

                Console.WriteLine();
                PrintProductTable(lowStockProducts);
                ShowReadOnlyDone();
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
                    ShowReadOnlyDone();
                    return;
                }

                decimal totalValue = _products.Sum(p => p.GetInventoryValue());
                Console.WriteLine();
                Console.WriteLine("Total inventory value: " + totalValue.ToString("N2", CultureInfo.CurrentCulture));
                ShowReadOnlyDone();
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
                int? id = InputHelper.GetValidIntCancelable("Enter category ID (0 = cancel): ", 1);
                if (!id.HasValue)
                    return null;

                Category found = _categories.FirstOrDefault(c => c.CategoryId == id.Value);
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
                int? id = InputHelper.GetValidIntCancelable("Enter supplier ID (0 = cancel): ", 1);
                if (!id.HasValue)
                    return null;

                Supplier found = _suppliers.FirstOrDefault(s => s.SupplierId == id.Value);
                if (found != null)
                    return found;

                Console.WriteLine("No supplier with that ID. Pick an ID from the list.");
            }
        }

        private Product PromptForExistingProduct(string prompt)
        {
            while (true)
            {
                int? id = InputHelper.GetValidIntCancelable(prompt, 1);
                if (!id.HasValue)
                    return null;

                Product found = _products.FirstOrDefault(p => p.ProductId == id.Value);
                if (found != null)
                    return found;

                Console.WriteLine("No product with that ID. Try again.");
            }
        }

        // --- Console formatting ---

        // Clears the screen, prints the task title, and shows cancel hints.
        private void BeginInteractiveScreen(string title)
        {
            Console.Clear();
            PrintHeading(title);
            InputHelper.WriteTextCancelHint();
            InputHelper.WriteIdCancelHint();
            Console.WriteLine();
        }

        // User chose cancel; main menu appears after the outer pause.
        private static void ShowCancelled()
        {
            Console.WriteLine();
            Console.WriteLine("Cancelled. Returning to the main menu after Continue.");
        }

        // Shown after list/report screens so the user knows how to go back.
        private static void ShowReadOnlyDone()
        {
            Console.WriteLine();
            Console.WriteLine("Use Continue below to return to the main menu.");
        }

        // Simple framed section title for the CLI.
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
