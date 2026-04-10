using System;

namespace InventoryManagementSystem.Models
{
    public class Product
    {
        public int ProductId { get; private set; }
        public string Name { get; private set; }
        public Category Category { get; private set; }
        public Supplier Supplier { get; private set; }
        public decimal Price { get; private set; }
        public int StockQuantity { get; private set; }

        public Product(int productId, string name, Category category, Supplier supplier, decimal price, int stockQuantity)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty.");
            if (category == null)
                throw new ArgumentException("Category is required.");
            if (supplier == null)
                throw new ArgumentException("Supplier is required.");
            if (price < 0)
                throw new ArgumentException("Price cannot be negative.");
            if (stockQuantity < 0)
                throw new ArgumentException("Stock quantity cannot be negative.");

            ProductId = productId;
            Name = name.Trim();
            Category = category;
            Supplier = supplier;
            Price = price;
            StockQuantity = stockQuantity;
        }

        public void UpdateDetails(string name, Category category, Supplier supplier, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty.");
            if (category == null)
                throw new ArgumentException("Category is required.");
            if (supplier == null)
                throw new ArgumentException("Supplier is required.");
            if (price < 0)
                throw new ArgumentException("Price cannot be negative.");

            Name = name.Trim();
            Category = category;
            Supplier = supplier;
            Price = price;
        }

        public void Restock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Restock quantity must be greater than zero.");

            StockQuantity += quantity;
        }

        public void DeductStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Deduction quantity must be greater than zero.");
            if (quantity > StockQuantity)
                throw new InvalidOperationException("Cannot deduct more than available stock.");

            StockQuantity -= quantity;
        }

        public decimal GetInventoryValue()
        {
            return Price * StockQuantity;
        }

        public override string ToString()
        {
            return $"[{ProductId}] {Name} | Category: {Category.Name} | Supplier: {Supplier.Name} | Price: {Price:N2} | Stock: {StockQuantity}";
        }
    }
}