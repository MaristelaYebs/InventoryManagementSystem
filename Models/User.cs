using System;

namespace InventoryManagementSystem.Models
{
    public class User
    {
        public int UserId { get; private set; }
        public string FullName { get; private set; }
        public string Role { get; private set; }

        public User(int userId, string fullName, string role)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("User full name cannot be empty.");

            if (string.IsNullOrWhiteSpace(role))
                throw new ArgumentException("User role cannot be empty.");

            UserId = userId;
            FullName = fullName.Trim();
            Role = role.Trim();
        }

        public override string ToString()
        {
            return $"[{UserId}] {FullName} ({Role})";
        }
    }
}