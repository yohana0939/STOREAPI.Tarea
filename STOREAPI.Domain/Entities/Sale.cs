using System;

// Name of student: Yohana Montero
// ID- 2025-0939
// Seccion: Saturdays 9am a 1

namespace STOREAPI.Domain.Entities
{
    public class Sale
    {
        public int Id { get; private set; }
        public DateTime SaleDate { get; private set; }
        public decimal TotalAmount { get; private set; }
        public string PaymentMethod { get; private set; }
        public string Status { get; private set; }
        public int CustomerId { get; private set; }

        // EF Core needs a parameterless constructor
        protected Sale() { }

        public Sale(DateTime saleDate, decimal totalAmount, string paymentMethod, string status, int customerId)
        {
            if (totalAmount < 0) throw new ArgumentException("TotalAmount cannot be negative.");
            if (string.IsNullOrWhiteSpace(paymentMethod)) throw new ArgumentException("PaymentMethod is required.");
            if (string.IsNullOrWhiteSpace(status)) throw new ArgumentException("Status is required.");

            SaleDate = saleDate;
            TotalAmount = totalAmount;
            PaymentMethod = paymentMethod;
            Status = status;
            CustomerId = customerId;
        }

        public void UpdateStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus)) throw new ArgumentException("Status cannot be empty.");
            Status = newStatus;
        }
    }
}