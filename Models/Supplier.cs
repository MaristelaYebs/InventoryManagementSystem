using System;

namespace InventoryManagementSystem.Models
{
    public class Supplier
    {
        public int SupplierId { get; private set; }
        public string Name { get; private set; }
        public string ContactNumber { get; private set; }

        public Supplier(int supplierId, string name, string contactNumber)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Supplier name cannot be empty.");

            if (string.IsNullOrWhiteSpace(contactNumber))
                throw new ArgumentException("Contact number cannot be empty.");

            SupplierId = supplierId;
            Name = name.Trim();
            ContactNumber = contactNumber.Trim();
        }

        public void UpdateSupplier(string newName, string newContactNumber)
        {
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Supplier name cannot be empty.");

            if (string.IsNullOrWhiteSpace(newContactNumber))
                throw new ArgumentException("Contact number cannot be empty.");

            Name = newName.Trim();
            ContactNumber = newContactNumber.Trim();
        }

        public override string ToString()
        {
            return $"[{SupplierId}] {Name} - {ContactNumber}";
        }
    }
}