using System;
using InventoryManagementSystem.Models;
using InventoryManagementSystem.Services;
using InventoryManagementSystem.Utilities;

namespace InventoryManagementSystem
{
    internal class Program
    {
        private const int MenuMin = 0;
        private const int MenuMax = 12;

        private const string AdminUsername = "admin";
        private const string AdminPassword = "admin123";

        // Runs login once, then the main menu loop until the user exits.
        private static void Main(string[] args)
        {
            User adminUser = PromptAdminLogin();
            if (adminUser == null)
                return;

            var inventoryService = new InventoryService(adminUser);
            bool exit = false;

            while (!exit)
            {
                try
                {
                    Console.Clear();
                    PrintMainMenu();
                    Console.WriteLine("  0 = Exit  |  In other screens: type cancel to go back, 0 cancels ID prompts.");
                    Console.WriteLine();

                    int choice = InputHelper.GetValidInt("Choose an option: ", MenuMin, MenuMax);
                    Console.WriteLine();

                    switch (choice)
                    {
                        case 1:
                            inventoryService.AddCategory();
                            break;
                        case 2:
                            inventoryService.AddSupplier();
                            break;
                        case 3:
                            inventoryService.AddProduct();
                            break;
                        case 4:
                            inventoryService.ViewProducts();
                            break;
                        case 5:
                            inventoryService.SearchProducts();
                            break;
                        case 6:
                            inventoryService.UpdateProduct();
                            break;
                        case 7:
                            inventoryService.DeleteProduct();
                            break;
                        case 8:
                            inventoryService.RestockProduct();
                            break;
                        case 9:
                            inventoryService.DeductStock();
                            break;
                        case 10:
                            inventoryService.ViewTransactionHistory();
                            break;
                        case 11:
                            inventoryService.ShowLowStockItems();
                            break;
                        case 12:
                            inventoryService.ComputeTotalInventoryValue();
                            break;
                        case 0:
                            exit = true;
                            Console.WriteLine("Thank you. Goodbye.");
                            break;
                    }

                    if (!exit)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey(true);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine();
                    Console.WriteLine("Something went wrong: " + ex.Message);
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey(true);
                }
            }
        }

        // Returns null when the user cancels (username or password cancel).
        private static User PromptAdminLogin()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=========================================");
                Console.WriteLine("              ADMIN LOGIN                ");
                Console.WriteLine("=========================================");
                Console.WriteLine();
                InputHelper.WriteTextCancelHint();
                Console.WriteLine("  (Password: type " + InputHelper.CancelToken + " to exit the program.)");
                Console.WriteLine();

                string username = InputHelper.GetNonEmptyStringCancelable("Username: ", minLength: 1, maxLength: 50);
                if (username == null)
                {
                    Console.WriteLine();
                    Console.WriteLine("Login cancelled. Goodbye.");
                    return null;
                }

                string password = InputHelper.GetPassword("Password: ", minLength: 1, maxLength: 128);
                if (password == null)
                {
                    Console.WriteLine("Login cancelled. Goodbye.");
                    return null;
                }

                if (username.Equals(AdminUsername, StringComparison.OrdinalIgnoreCase) &&
                    password == AdminPassword)
                {
                    Console.WriteLine();
                    Console.WriteLine("Login successful.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey(true);

                    return new User(userId: 1, fullName: AdminUsername, role: "Administrator");
                }

                Console.WriteLine();
                Console.WriteLine("Invalid username or password. Please try again.");
                Console.WriteLine("Press any key to retry...");
                Console.ReadKey(true);
            }
        }

        // Main command list; 0 exits the application.
        private static void PrintMainMenu()
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("   CLI-Based Inventory Management System ");
            Console.WriteLine("=========================================");
            Console.WriteLine(" 1. Add Category");
            Console.WriteLine(" 2. Add Supplier");
            Console.WriteLine(" 3. Add Product");
            Console.WriteLine(" 4. View All Products");
            Console.WriteLine(" 5. Search Product");
            Console.WriteLine(" 6. Update Product");
            Console.WriteLine(" 7. Delete Product");
            Console.WriteLine(" 8. Restock Product");
            Console.WriteLine(" 9. Deduct Stock");
            Console.WriteLine("10. View Transaction History");
            Console.WriteLine("11. Show Low-Stock Items");
            Console.WriteLine("12. Compute Total Inventory Value");
            Console.WriteLine(" 0. Exit");
            Console.WriteLine("=========================================");
        }
    }
}
