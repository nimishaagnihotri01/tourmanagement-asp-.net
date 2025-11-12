using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TourManagementSystem.Models
{
    public class Booking
    {
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public Customer? Customer { get; set; }

        [Required]
        public int TourPackageId { get; set; }

        [ForeignKey("TourPackageId")]
        public TourPackage? TourPackage { get; set; }

        [Required]
        public DateTime BookingDate { get; set; } = DateTime.Now;

        public string? Status { get; set; }
    }
}
