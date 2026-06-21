using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DotnetLabs.Models;

public class Property
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Required, MaxLength(200)]
    public string City { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string Address { get; set; } = string.Empty;

    [Range(1, 100)]
    public int MaxGuests { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    [Range(0.01, 100000)]
    public decimal PricePerNight { get; set; }

    public double AverageRating { get; set; } = 0;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int HostId { get; set; }
    public User Host { get; set; } = null!;

    public int PropertyTypeId { get; set; }
    public PropertyType PropertyType { get; set; } = null!;

    public ICollection<Booking> Bookings { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}
