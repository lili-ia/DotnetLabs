using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DotnetLabs.Models;

public enum PaymentStatus
{
    Pending,
    Completed,
    Refunded
}

public class Payment
{
    public int Id { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Amount { get; set; }

    [Required, MaxLength(50)]
    public string Method { get; set; } = "Card";

    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    public DateTime PaidAt { get; set; } = DateTime.UtcNow;

    public int BookingId { get; set; }
    public Booking Booking { get; set; } = null!;
}
