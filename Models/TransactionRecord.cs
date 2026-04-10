using System;

namespace InventoryManagementSystem.Models
{
    public class TransactionRecord
    {
        public int TransactionId { get; private set; }
        public Product Product { get; private set; }
        public string TransactionType { get; private set; }
        public int Quantity { get; private set; }
        public DateTime Date { get; private set; }
        public string PerformedBy { get; private set; }

        public TransactionRecord(int transactionId, Product product, string transactionType, int quantity, string performedBy)
        {
            if (product == null)
                throw new ArgumentException("Product is required.");
            if (string.IsNullOrWhiteSpace(transactionType))
                throw new ArgumentException("Transaction type is required.");
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");
            if (string.IsNullOrWhiteSpace(performedBy))
                throw new ArgumentException("PerformedBy is required.");

            TransactionId = transactionId;
            Product = product;
            TransactionType = transactionType.Trim();
            Quantity = quantity;
            Date = DateTime.Now;
            PerformedBy = performedBy.Trim();
        }

        public override string ToString()
        {
            return $"[{TransactionId}] {Date:G} | {TransactionType} | Product: {Product.Name} | Qty: {Quantity} | By: {PerformedBy}";
        }
    }
}