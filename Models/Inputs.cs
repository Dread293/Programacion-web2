using Practica01.Enums;

namespace Practica01.Models;

public class Input
{
    public int Id { get; set; }
    public int? SupplierId { get; set; }
    public int? EntityId { get; set; }
    public DateTime PurchaseDate { get; set; }
    public decimal TotalPrice { get; set; }
    public States State { get; set; }
    public string? Slug { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public Supplier? Supplier { get; set; }
    public Entity? Entity { get; set; }
    public ICollection<InputDetail>? InputDetails { get; set; }
}