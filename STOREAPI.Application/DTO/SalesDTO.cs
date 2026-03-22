using System;
using System.ComponentModel.DataAnnotations.Schema;

// Name of student: Yohana Montero
// ID- 2025-0939
// Seccion: Saturdays 9am a 1

namespace STOREAPI.Application.DTO
{
    public class SalesDTO
    {
        [Column("SalesId")]
        public int Id { get; set; }
        public DateTime SaleDate { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentMethod { get; set; }
        public string Status { get; set; }
        public int CustomerId { get; set; }
    }
}