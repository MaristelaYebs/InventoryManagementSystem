using System;

namespace InventoryManagementSystem.Models
{
    public class Category
    {
        public int CategoryId { get; private set; }
        public string Name { get; private set; }

        public Category(int categoryId, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Category name cannot be empty.");

            CategoryId = categoryId;
            Name = name.Trim();
        }

        public void UpdateName(string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Category name cannot be empty.");

            Name = newName.Trim();
        }

        public override string ToString()
        {
            return $"[{CategoryId}] {Name}";
        }
    }
}